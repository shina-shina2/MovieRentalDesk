using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace MovieRentalDesk;

// Read-only customer preview. The dropdown is for the class demo, not authentication.
public sealed class CustomerDashboardForm : Form
{
    private readonly ComboBox cboCustomer = new();
    private readonly ComboBox cboLinkView = new();
    private readonly Label lblName = new();
    private readonly Label lblEmail = new();
    private readonly Label lblPhone = new();
    private readonly Label lblStatus = new();
    private readonly Label lblBalance = new();
    private readonly Label lblLinks = new();
    private readonly Label lblEmpty = new();
    private readonly DataGridView dgvLinks = new();
    private readonly Button btnRefresh = new();
    private int? selectedCustomerId;
    private bool loadingCustomerList;

    public CustomerDashboardForm()
    {
        Text = "Customer Dashboard";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(940, 620);
        MinimumSize = new Size(780, 520);
        Font = new Font("Segoe UI", 9F);
        BuildControls();
        Load += (_, _) => LoadCustomerList();
    }

    private void BuildControls()
    {
        var heading = new Label
        {
            Text = "Customer Dashboard",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(20, 16)
        };
        var note = new Label
        {
            Text = "Demo view: choosing a customer ID is not secure authentication.",
            AutoSize = true,
            Location = new Point(20, 55)
        };
        var lblCustomer = new Label { Text = "Customer:", AutoSize = true, Location = new Point(20, 99) };
        cboCustomer.Name = "cboCustomer";
        cboCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCustomer.Location = new Point(100, 94);
        cboCustomer.Size = new Size(360, 25);
        cboCustomer.SelectedIndexChanged += (_, _) =>
        {
            if (!loadingCustomerList) LoadDashboard();
        };

        btnRefresh.Name = "btnRefresh";
        btnRefresh.Text = "Refresh";
        btnRefresh.Location = new Point(475, 93);
        btnRefresh.Size = new Size(96, 28);
        btnRefresh.Click += (_, _) => LoadDashboard();

        lblName.Location = new Point(20, 148);
        lblEmail.Location = new Point(20, 177);
        lblPhone.Location = new Point(20, 206);
        lblStatus.Location = new Point(20, 235);
        lblBalance.Location = new Point(510, 177);
        lblLinks.Location = new Point(510, 206);
        foreach (var label in new[] { lblName, lblEmail, lblPhone, lblStatus, lblBalance, lblLinks })
        {
            label.AutoSize = true;
        }

        var linksHeading = new Label
        {
            Text = "Streaming links and rental history",
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            Location = new Point(20, 280),
            AutoSize = true
        };
        var viewLabel = new Label { Text = "Show:", AutoSize = true, Location = new Point(600, 285) };
        cboLinkView.Name = "cboLinkView";
        cboLinkView.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLinkView.Items.AddRange(new object[] { "Active links", "All rentals" });
        cboLinkView.SelectedIndex = 0;
        cboLinkView.Location = new Point(650, 280);
        cboLinkView.Size = new Size(240, 25);
        cboLinkView.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        viewLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cboLinkView.SelectedIndexChanged += (_, _) => LoadLinkGrid();


        dgvLinks.Name = "dgvLinks";
        dgvLinks.Location = new Point(20, 320);
        dgvLinks.Size = new Size(890, 245);
        dgvLinks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                          AnchorStyles.Left | AnchorStyles.Right;

        dgvLinks.ReadOnly = true;
        dgvLinks.AllowUserToAddRows = false;
        dgvLinks.AllowUserToDeleteRows = false;
        dgvLinks.MultiSelect = false;
        dgvLinks.RowHeadersVisible = false;
        dgvLinks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvLinks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        // Give the movie title more room.
        dgvLinks.DataBindingComplete += (_, _) =>
        {
            if (dgvLinks.Columns.Contains("Movie"))
            {
                dgvLinks.Columns["Movie"].FillWeight = 220;
                dgvLinks.Columns["Movie"].DefaultCellStyle.WrapMode =
                    DataGridViewTriState.True;
            }

            foreach (DataGridViewRow row in dgvLinks.Rows)
            {
                if (row.Cells["Movie"]?.Value is string title)
                    row.Cells["Movie"].ToolTipText = title;
            }
        };

        lblEmpty.Text = "No active streaming links for this customer.";
        lblEmpty.AutoSize = true;
        lblEmpty.Location = new Point(30, 350);
        lblEmpty.Visible = false;

        // Add the controls to the actual form.
        Controls.AddRange(new Control[]
        {
    heading, note, lblCustomer, cboCustomer, btnRefresh,
    lblName, lblEmail, lblPhone, lblStatus, lblBalance, lblLinks,
    linksHeading, viewLabel, cboLinkView, dgvLinks, lblEmpty
        });

        lblEmpty.BringToFront();

    }

    private void LoadCustomerList()
    {
        loadingCustomerList = true;
        try
        {
            DataTable customers = Db.Query(
                "SELECT customer_id, CONCAT(first_name, ' ', last_name, ' (ID ', customer_id, ')') AS display_name " +
                "FROM Customer ORDER BY customer_id");
            cboCustomer.DisplayMember = "display_name";
            cboCustomer.ValueMember = "customer_id";
            cboCustomer.DataSource = customers;
            if (customers.Rows.Count == 0) ClearDashboard();
        }
        catch (SqlException ex)
        {
            ClearDashboard();
            ShowError(ex);
        }
        finally
        {
            loadingCustomerList = false;
        }
        LoadDashboard();
    }

    private void LoadDashboard()
    {
        if (loadingCustomerList) return;
        if (cboCustomer.SelectedValue is not int customerId)
        {
            ClearDashboard();
            return;
        }

        try
        {
            DataTable details = Db.Query(
                "SELECT first_name, last_name, email, phone, is_active " +
                "FROM Customer WHERE customer_id = @id",
                Db.P("@id", SqlDbType.Int, 0, customerId));
            if (details.Rows.Count == 0)
            {
                ClearDashboard();
                return;
            }
            selectedCustomerId = customerId;
            DataRow c = details.Rows[0];
            lblName.Text = $"Name: {c["first_name"]} {c["last_name"]}";
            lblEmail.Text = $"Email: {c["email"]}";
            lblPhone.Text = $"Phone: {(c["phone"] == DBNull.Value ? "Not provided" : c["phone"])}";
            lblStatus.Text = "Status: " + (Convert.ToBoolean(c["is_active"]) ? "Active" : "Inactive");

            // Rental charges are calculated from history (there is no payments table).
            DataTable totals = Db.Query(
                "SELECT CAST(COALESCE(SUM(charged_amount), 0) AS DECIMAL(10, 2)) AS charges, " +
                "COUNT(CASE WHEN expire_time > GETDATE() AND manually_expired_at IS NULL THEN 1 END) AS active_links " +
                "FROM Rental WHERE customer_id = @id",
                Db.P("@id", SqlDbType.Int, 0, customerId));
            decimal balance = Convert.ToDecimal(totals.Rows[0]["charges"]);
            int active = Convert.ToInt32(totals.Rows[0]["active_links"]);
            lblBalance.Text = $"Balance owed (rental charges): {balance:C2}";
            lblLinks.Text = $"Active links: {active} / 5";
            LoadLinkGrid();
        }
        catch (SqlException ex)
        {
            ClearDashboard();
            ShowError(ex);
        }
    }

    private void LoadLinkGrid()
    {
        if (!selectedCustomerId.HasValue) return;
        bool activeOnly = cboLinkView.SelectedIndex != 1;
        try
        {
            // Both views use the same database records; only the filter changes.
            string sql =
                "SELECT r.rental_id AS [Rental ID], m.title AS Movie, " +
                "r.rental_at AS [Rented At], r.expire_time AS [Expires At], " +
                "CASE WHEN r.manually_expired_at IS NOT NULL THEN 'Manually Expired' " +
                "WHEN r.expire_time <= GETDATE() THEN 'Expired' " +
                "ELSE 'Active' END AS [Link Status] " +
                "FROM Rental r INNER JOIN Movie m ON m.movie_id = r.movie_id " +
                "WHERE r.customer_id = @id " +
                (activeOnly ? "AND r.expire_time > GETDATE() AND r.manually_expired_at IS NULL " : "") +
                "ORDER BY r.rental_at DESC, r.rental_id DESC";
            DataTable links = Db.Query(sql,
                Db.P("@id", SqlDbType.Int, 0, selectedCustomerId.Value));
            dgvLinks.DataSource = links;
            if (dgvLinks.Columns.Contains("Movie"))
            {
                dgvLinks.Columns["Movie"].FillWeight = 220;
                dgvLinks.Columns["Movie"].MinimumWidth = 220;
            }
            if (dgvLinks.Columns.Contains("Rental ID"))
                dgvLinks.Columns["Rental ID"].FillWeight = 75;
            lblEmpty.Text = activeOnly
                ? "No active streaming links for this customer. Choose 'All rentals' to see past links."
                : "No rental history for this customer.";
            lblEmpty.Visible = links.Rows.Count == 0;
            if (lblEmpty.Visible) lblEmpty.BringToFront();
        }
        catch (SqlException ex)
        {
            dgvLinks.DataSource = null;
            lblEmpty.Visible = false;
            ShowError(ex);
        }
    }

    private void ClearDashboard()
    {
        selectedCustomerId = null;
        lblName.Text = "No customer selected";
        lblEmail.Text = lblPhone.Text = lblStatus.Text = lblBalance.Text = lblLinks.Text = "";
        dgvLinks.DataSource = null;
        lblEmpty.Visible = false;
    }

    private static void ShowError(SqlException ex)
    {
        MessageBox.Show("Could not load customer data: " + ex.Message,
            "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}