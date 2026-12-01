using System.Data;
using Microsoft.Data.SqlClient;

namespace MovieRentalDesk;

// Customer screen: shows all customers with the balance each one owes,
// and lets an employee add, update, deactivate (or reactivate) and
// search for a customer. Balance owed is SUM(charged_amount) over the
// customer's rentals, $5 per rental, so it is not stored anywhere.
public partial class CustomerForm : Form
{
    public CustomerForm()
    {
        InitializeComponent();
    }

    private void CustomerForm_Load(object sender, EventArgs e)
    {
        LoadCustomers();
    }

    private void LoadCustomers()
    {
        dgvCustomers.DataSource = Db.Query(
            "SELECT c.customer_id AS ID, c.first_name AS [First Name], c.last_name AS [Last Name], " +
            "       c.email AS Email, c.phone AS Phone, c.is_active AS Active, " +
            "       COUNT(r.rental_id) AS Rentals, " +
            "       CAST(COALESCE(SUM(r.charged_amount), 0) AS DECIMAL(10,2)) AS [Balance Owed] " +
            "FROM Customer AS c LEFT JOIN Rental AS r ON r.customer_id = c.customer_id " +
            "WHERE (c.first_name + N' ' + c.last_name LIKE @pattern OR c.email LIKE @pattern) " +
            "  AND (@activeOnly = 0 OR c.is_active = 1) " +
            "GROUP BY c.customer_id, c.first_name, c.last_name, c.email, c.phone, c.is_active " +
            "ORDER BY c.customer_id",
            Db.P("@pattern", SqlDbType.NVarChar, 202, "%" + txtSearch.Text.Trim() + "%"),
            Db.P("@activeOnly", SqlDbType.Bit, 1, chkActiveOnly.Checked));
    }

    private void btnSearch_Click(object sender, EventArgs e)
    {
        LoadCustomers();
    }

    private void btnShowAll_Click(object sender, EventArgs e)
    {
        txtSearch.Text = "";
        chkActiveOnly.Checked = false;
        LoadCustomers();
    }

    private void chkActiveOnly_CheckedChanged(object sender, EventArgs e)
    {
        LoadCustomers();
    }

    // Clicking a row fills the Update box below with that customer.
    private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvCustomers.CurrentRow == null)
            return;

        DataGridViewRow row = dgvCustomers.CurrentRow;
        txtEditFirst.Text = Convert.ToString(row.Cells["First Name"].Value);
        txtEditLast.Text = Convert.ToString(row.Cells["Last Name"].Value);
        txtEditEmail.Text = Convert.ToString(row.Cells["Email"].Value);
        txtEditPhone.Text = Convert.ToString(row.Cells["Phone"].Value);
        lblBalance.Text = "Balance owed: $" + row.Cells["Balance Owed"].Value +
                          " (" + row.Cells["Rentals"].Value + " rental(s))";
        btnDeactivate.Enabled = Convert.ToBoolean(row.Cells["Active"].Value);
        btnReactivate.Enabled = !Convert.ToBoolean(row.Cells["Active"].Value);
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        string first = txtFirst.Text.Trim();
        string last = txtLast.Text.Trim();
        string email = txtEmail.Text.Trim();
        string phone = txtPhone.Text.Trim();

        // 1. Check the required fields first. Phone can be blank.
        if (first == "" || last == "" || email == "")
        {
            MessageBox.Show("First name, last name and email are required.");
            return;
        }
        if (first.Length > 100 || last.Length > 100 || email.Length > 255 || phone.Length > 20)
        {
            MessageBox.Show("Names can be up to 100 characters, email up to 255 and phone up to 20.");
            return;
        }

        // Phone is optional, so save NULL if it's blank.
        object phoneValue = DBNull.Value;
        if (phone != "")
            phoneValue = phone;

        // 2. Send the INSERT with parameters. is_active uses its default (1).
        try
        {
            Db.Execute(
                "INSERT INTO Customer (first_name, last_name, email, phone) " +
                "VALUES (@first, @last, @email, @phone)",
                Db.P("@first", SqlDbType.NVarChar, 100, first),
                Db.P("@last", SqlDbType.NVarChar, 100, last),
                Db.P("@email", SqlDbType.NVarChar, 255, email),
                Db.P("@phone", SqlDbType.VarChar, 20, phoneValue));

            MessageBox.Show($"Added {first} {last}.");
            txtFirst.Text = "";
            txtLast.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            LoadCustomers();                     // 3. Refresh the grid.
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
            // UQ_Customer_Email
            MessageBox.Show($"A customer with the email {email} already exists.");
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                "Could not add customer: " + ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        if (dgvCustomers.CurrentRow == null)
        {
            MessageBox.Show("Select a customer in the list first.");
            return;
        }

        string first = txtEditFirst.Text.Trim();
        string last = txtEditLast.Text.Trim();
        string email = txtEditEmail.Text.Trim();
        string phone = txtEditPhone.Text.Trim();

        // 1. Check the required fields first, same as Add. Phone can be blank.
        if (first == "" || last == "" || email == "")
        {
            MessageBox.Show("First name, last name and email are required.");
            return;
        }
        if (first.Length > 100 || last.Length > 100 || email.Length > 255 || phone.Length > 20)
        {
            MessageBox.Show("Names can be up to 100 characters, email up to 255 and phone up to 20.");
            return;
        }

        // Phone is optional, so save NULL if it's blank.
        object phoneValue = DBNull.Value;
        if (phone != "")
            phoneValue = phone;

        int id = Convert.ToInt32(dgvCustomers.CurrentRow.Cells["ID"].Value);

        // 2. Send the UPDATE with parameters.
        try
        {
            int rows = Db.Execute(
                "UPDATE Customer SET first_name = @first, last_name = @last, " +
                "email = @email, phone = @phone WHERE customer_id = @id",
                Db.P("@first", SqlDbType.NVarChar, 100, first),
                Db.P("@last", SqlDbType.NVarChar, 100, last),
                Db.P("@email", SqlDbType.NVarChar, 255, email),
                Db.P("@phone", SqlDbType.VarChar, 20, phoneValue),
                Db.P("@id", SqlDbType.Int, 4, id));

            if (rows == 0)
                MessageBox.Show("That customer no longer exists. Refresh the list and try again.");
            else
                MessageBox.Show($"Updated {first} {last}.");

            LoadCustomers();                     // 3. Refresh the grid.
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
            // UQ_Customer_Email
            MessageBox.Show($"A customer with the email {email} already exists.");
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                "Could not update customer: " + ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnDeactivate_Click(object sender, EventArgs e)
    {
        if (dgvCustomers.CurrentRow == null)
        {
            MessageBox.Show("Select a customer in the list first.");
            return;
        }

        int id = Convert.ToInt32(dgvCustomers.CurrentRow.Cells["ID"].Value);
        string name = txtEditFirst.Text.Trim() + " " + txtEditLast.Text.Trim();

        // Warn if they still hold active links: an inactive customer
        // should not have any.
        int activeLinks = Convert.ToInt32(Db.Scalar(
            "SELECT COUNT(*) FROM Rental WHERE customer_id = @id " +
            "AND expire_time > GETDATE() AND manually_expired_at IS NULL",
            Db.P("@id", SqlDbType.Int, 4, id)));


        if (activeLinks > 0)
        {
            MessageBox.Show(
                $"{name} still has {activeLinks} active streaming link(s). " +
                "Expire these links before deactivating the customer.",
                "Cannot Deactivate",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
            return;
        }

        var answer = MessageBox.Show(
        "Deactivate " + name + "?",
        "Deactivate customer",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

        if (answer != DialogResult.Yes)
            return;

        try
        {
            Db.Execute("UPDATE Customer SET is_active = 0 WHERE customer_id = @id",
                Db.P("@id", SqlDbType.Int, 4, id));
            MessageBox.Show(name + " is now inactive.");
            LoadCustomers();
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                "Could not deactivate customer: " + ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnReactivate_Click(object sender, EventArgs e)
    {
        if (dgvCustomers.CurrentRow == null)
        {
            MessageBox.Show("Select a customer in the list first.");
            return;
        }

        int id = Convert.ToInt32(dgvCustomers.CurrentRow.Cells["ID"].Value);
        string name = txtEditFirst.Text.Trim() + " " + txtEditLast.Text.Trim();

        try
        {
            Db.Execute("UPDATE Customer SET is_active = 1 WHERE customer_id = @id",
                Db.P("@id", SqlDbType.Int, 4, id));
            MessageBox.Show(name + " is active again.");
            LoadCustomers();
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                "Could not reactivate customer: " + ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
