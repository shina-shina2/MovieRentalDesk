using System.Data;
using Microsoft.Data.SqlClient;

namespace MovieRentalDesk;

// Rental screen: create a $5 rental link (valid for 24 hours), see the
// selected customer's active links and balance owed, and expire a link early.
// Balance owed is not stored. It is SUM(charged_amount) over the customer's
// rentals, so a rental is only one INSERT and needs no transaction.
public partial class RentalForm : Form
{
    private const int MaxActiveLinks = 5;   // BR-10

    public RentalForm()
    {
        InitializeComponent();
    }

    private void RentalForm_Load(object sender, EventArgs e)
    {
        // Active customers and employees only. ALL movies are listed on
        // purpose: an unavailable movie must be pickable so Rent can
        // refuse it with a clear message. Available movies come first,
        // unavailable ones are labelled.
        BindCombo(cboCustomer, "customer_id",
            "SELECT customer_id, CONCAT(first_name, N' ', last_name, N' (#', customer_id, N')') AS label " +
            "FROM Customer WHERE is_active = 1 ORDER BY last_name, first_name");
        BindCombo(cboMovie, "movie_id",
            "SELECT movie_id, title + CASE WHEN is_available = 0 THEN N' (Unavailable)' ELSE N'' END AS label " +
            "FROM Movie ORDER BY is_available DESC, title");
        BindCombo(cboEmployee, "employee_id",
            "SELECT employee_id, first_name + N' ' + last_name AS label " +
            "FROM Employee WHERE is_active = 1 ORDER BY last_name, first_name");

        LoadCustomerInfo();
        LoadRentals();
    }

    private static void BindCombo(ComboBox cbo, string valueMember, string sql)
    {
        cbo.DisplayMember = "label";
        cbo.ValueMember = valueMember;
        cbo.DataSource = Db.Query(sql);
    }

    private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadCustomerInfo();
        LoadRentals();
    }

    // Active links and balance owed for the selected customer.
    // Balance owed = SUM(charged_amount) over all their rentals ($5 each).
    private void LoadCustomerInfo()
    {
        if (cboCustomer.SelectedValue == null)
        {
            lblActiveLinks.Text = "Active links: -";
            lblBalance.Text = "Balance owed: -";
            return;
        }

        int customerId = Convert.ToInt32(cboCustomer.SelectedValue);

        int active = Convert.ToInt32(Db.Scalar(
            "SELECT COUNT(*) FROM Rental " +
            "WHERE customer_id = @customer AND expire_time > GETDATE() AND manually_expired_at IS NULL",
            Db.P("@customer", SqlDbType.Int, 4, customerId)));

        object balance = Db.Scalar(
            "SELECT CAST(COALESCE(SUM(charged_amount), 0) AS DECIMAL(10,2)) " +
            "FROM Rental WHERE customer_id = @customer",
            Db.P("@customer", SqlDbType.Int, 4, customerId));

        lblActiveLinks.Text = "Active links: " + active + " of " + MaxActiveLinks;
        lblBalance.Text = "Balance owed: $" + balance;
    }

    // The grid shows the selected customer's links. Tick
    // "Active links only" to hide expired ones.
    private void LoadRentals()
    {
        // -1 means no customer picked yet, so show every rental.
        int customerId = -1;
        if (cboCustomer.SelectedValue != null)
            customerId = Convert.ToInt32(cboCustomer.SelectedValue);

        dgvRentals.DataSource = Db.Query(
            "SELECT r.rental_id AS ID, r.rental_at AS [Rented At], " +
            "       c.first_name + N' ' + c.last_name AS Customer, m.title AS Movie, " +
            "       e.first_name + N' ' + e.last_name AS [Processed By], " +
            "       r.charged_amount AS Charged, r.expire_time AS [Expires], " +
            "       CASE WHEN r.manually_expired_at IS NOT NULL THEN 'Manually expired' " +
            "            WHEN r.expire_time <= GETDATE() THEN 'Expired' " +
            "            ELSE 'Unexpired' END AS Status " +
            "FROM Rental AS r " +
            "JOIN Customer AS c ON c.customer_id = r.customer_id " +
            "JOIN Movie AS m ON m.movie_id = r.movie_id " +
            "JOIN Employee AS e ON e.employee_id = r.employee_id " +
            "WHERE (@customer = -1 OR r.customer_id = @customer) " +
            "  AND (@activeOnly = 0 OR (r.manually_expired_at IS NULL AND r.expire_time > GETDATE())) " +
            "ORDER BY r.rental_at DESC, r.rental_id DESC",
            Db.P("@customer", SqlDbType.Int, 4, customerId),
            Db.P("@activeOnly", SqlDbType.Bit, 1, chkActive.Checked));
    }

    private void chkActive_CheckedChanged(object sender, EventArgs e)
    {
        LoadRentals();
    }

    private void btnCreate_Click(object sender, EventArgs e)
    {
        if (cboCustomer.SelectedValue == null ||
            cboMovie.SelectedValue == null ||
            cboEmployee.SelectedValue == null)
        {
            MessageBox.Show("Choose a customer, a movie and the employee processing the rental.");
            return;
        }

        int customerId = Convert.ToInt32(cboCustomer.SelectedValue);
        int movieId = Convert.ToInt32(cboMovie.SelectedValue);
        int employeeId = Convert.ToInt32(cboEmployee.SelectedValue);

        try
        {
            // BR-10: a customer can have at most 5 active links. Manually
            // expired ones and ones past their 24 hours don't count.
            int active = Convert.ToInt32(Db.Scalar(
                "SELECT COUNT(*) FROM Rental " +
                "WHERE customer_id = @customer AND expire_time > GETDATE() AND manually_expired_at IS NULL",
                Db.P("@customer", SqlDbType.Int, 4, customerId)));

            if (active >= MaxActiveLinks)
            {
                MessageBox.Show($"{cboCustomer.Text} already has {MaxActiveLinks} active links. " +
                                "Expire one or wait for one to run out.");
                return;
            }

            // Unavailable movie: refused here, with a clear message, before
            // anything is saved.
            object available = Db.Scalar(
                "SELECT is_available FROM Movie WHERE movie_id = @movie",
                Db.P("@movie", SqlDbType.Int, 4, movieId));

            if (available == DBNull.Value || Convert.ToBoolean(available) == false)
            {
                MessageBox.Show(cboMovie.Text + " is unavailable, so it cannot be rented.");
                return;
            }

            // The WHERE part re-checks everything in the same statement, so the rental
            // is only saved if the customer, movie and employee are still valid.
            int rows = Db.Execute(
                "DECLARE @now DATETIME2(0) = CONVERT(DATETIME2(0), GETDATE()); " +
                "INSERT INTO Rental (rental_at, charged_amount, customer_id, movie_id, employee_id, " +
                "                    created_time, expire_time, manually_expired_at) " +
                "SELECT @now, 5.00, @customer, @movie, @employee, @now, DATEADD(HOUR, 24, @now), NULL " +
                "WHERE EXISTS (SELECT 1 FROM Customer WHERE customer_id = @customer AND is_active = 1) " +
                "  AND EXISTS (SELECT 1 FROM Movie WHERE movie_id = @movie AND is_available = 1) " +
                "  AND EXISTS (SELECT 1 FROM Employee WHERE employee_id = @employee AND is_active = 1) " +
                "  AND (SELECT COUNT(*) FROM Rental WHERE customer_id = @customer " +
                "       AND expire_time > GETDATE() AND manually_expired_at IS NULL) < 5",
                Db.P("@customer", SqlDbType.Int, 4, customerId),
                Db.P("@movie", SqlDbType.Int, 4, movieId),
                Db.P("@employee", SqlDbType.Int, 4, employeeId));

            if (rows == 0)
            {
                MessageBox.Show("The rental was not created. The customer, movie or employee " +
                                "may have changed. Please try again.");
                return;
            }

            MessageBox.Show($"Rental created. {cboCustomer.Text} was charged $5.00 for {cboMovie.Text}. " +
                            "The link is good for 24 hours.");
            LoadCustomerInfo();
            LoadRentals();
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                "Could not create rental: " + ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnExpire_Click(object sender, EventArgs e)
    {
        if (dgvRentals.CurrentRow == null)
        {
            MessageBox.Show("Select a rental in the list first.");
            return;
        }

        int rentalId = Convert.ToInt32(dgvRentals.CurrentRow.Cells["ID"].Value);
        string movie = Convert.ToString(dgvRentals.CurrentRow.Cells["Movie"].Value);
        string status = Convert.ToString(dgvRentals.CurrentRow.Cells["Status"].Value);

        if (status != "Unexpired")
        {
            MessageBox.Show("That link has already expired.");
            return;
        }

        // Expire Link asks for confirmation first. Expiring only sets
        // manually_expired_at: the $5 charge stays and the rental
        // record is kept.
        var answer = MessageBox.Show(
            "Expire the link for \"" + movie + "\" (rental " + rentalId + ") now? " +
            "The $5.00 charge stays and the rental record is kept.",
            "Expire link",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes)
            return;

        try
        {
            // Only links that are still running can be expired early.
            int rows = Db.Execute(
                "UPDATE Rental SET manually_expired_at = CONVERT(DATETIME2(0), GETDATE()) " +
                "WHERE rental_id = @id AND manually_expired_at IS NULL AND expire_time > GETDATE()",
                Db.P("@id", SqlDbType.Int, 4, rentalId));

            if (rows == 0)
                MessageBox.Show("That link has already expired.");
            else
                MessageBox.Show($"Rental {rentalId} was expired.");

            LoadCustomerInfo();
            LoadRentals();
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                "Could not expire the link: " + ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
