using System.Data;
using Microsoft.Data.SqlClient;

namespace MovieRentalDesk;

// Reports screen: five buttons, one per report from the Lab 9 Queries file.
// Each button runs its query live against the database and shows the rows
// in the grid. Report 1 uses a start date and Report 4 uses a movie type.
public partial class ReportsForm : Form
{
    // Which report is showing. 0 is Report 1, 1 is Report 2, and so on.
    private int reportNumber;

    public ReportsForm()
    {
        InitializeComponent();
    }

    private void ReportsForm_Load(object sender, EventArgs e)
    {
        dtpFrom.Value = new DateTime(2026, 9, 1);
        cboType.SelectedItem = "Drama";

        // Show the first report on open.
        reportNumber = 0;
        RunReport();
    }

    private void btnReport1_Click(object sender, EventArgs e)
    {
        reportNumber = 0;
        RunReport();
    }

    private void btnReport2_Click(object sender, EventArgs e)
    {
        reportNumber = 1;
        RunReport();
    }

    private void btnReport3_Click(object sender, EventArgs e)
    {
        reportNumber = 2;
        RunReport();
    }

    private void btnReport4_Click(object sender, EventArgs e)
    {
        reportNumber = 3;
        RunReport();
    }

    private void btnReport5_Click(object sender, EventArgs e)
    {
        reportNumber = 4;
        RunReport();
    }

    private void RunReport()
    {
        // Report 1 needs the date, Report 4 needs the movie type.
        bool isMonthly = reportNumber == 0;
        bool isByType = reportNumber == 3;

        lblFrom.Visible = isMonthly;
        dtpFrom.Visible = isMonthly;
        lblType.Visible = isByType;
        cboType.Visible = isByType;

        try
        {
            switch (reportNumber)
            {
                case 0:
                    // Report 1: money made from rentals each month.
                    dgvReport.DataSource = Db.Query(
                        "SELECT YEAR(r.rental_at) AS [Year], MONTH(r.rental_at) AS [Month], " +
                        "       COUNT(*) AS [Rentals], " +
                        "       CAST(SUM(r.charged_amount) AS DECIMAL(10,2)) AS [Income] " +
                        "FROM Rental AS r " +
                        "WHERE r.rental_at >= @from " +
                        "GROUP BY YEAR(r.rental_at), MONTH(r.rental_at) " +
                        "ORDER BY [Year], [Month]",
                        Db.P("@from", SqlDbType.Date, 3, dtpFrom.Value.Date));
                    break;

                case 1:
                    // Report 2: customers with the most rentals (ties share a rank).
                    dgvReport.DataSource = Db.Query(
                        "SELECT DENSE_RANK() OVER (ORDER BY COUNT(r.rental_id) DESC) AS [Rank], " +
                        "       c.customer_id AS [Customer ID], c.first_name AS [First Name], " +
                        "       c.last_name AS [Last Name], COUNT(r.rental_id) AS [Rentals], " +
                        "       CAST(SUM(r.charged_amount) AS DECIMAL(10,2)) AS [Total Spent] " +
                        "FROM Customer AS c JOIN Rental AS r ON r.customer_id = c.customer_id " +
                        "WHERE EXISTS (SELECT 1 FROM Rental AS rr WHERE rr.customer_id = c.customer_id) " +
                        "GROUP BY c.customer_id, c.first_name, c.last_name " +
                        "ORDER BY [Rank], c.customer_id");
                    break;

                case 2:
                    // Report 3: movies rented the most (ties share a rank, 0 rentals included).
                    dgvReport.DataSource = Db.Query(
                        "SELECT DENSE_RANK() OVER (ORDER BY COUNT(r.rental_id) DESC) AS [Rank], " +
                        "       m.movie_id AS [Movie ID], m.title AS Title, m.movie_type AS [Type], " +
                        "       COUNT(r.rental_id) AS [Rentals] " +
                        "FROM Movie AS m LEFT JOIN Rental AS r ON r.movie_id = m.movie_id " +
                        "GROUP BY m.movie_id, m.title, m.movie_type " +
                        "ORDER BY [Rank], m.title");
                    break;

                case 3:
                    // Report 4: rentals for the chosen movie type.
                    dgvReport.DataSource = Db.Query(
                        "SELECT r.rental_id AS [Rental ID], r.rental_at AS [Rented At], " +
                        "       c.first_name + N' ' + c.last_name AS Customer, " +
                        "       m.title AS Movie, m.movie_type AS [Type], " +
                        "       e.first_name + N' ' + e.last_name AS [Processed By], " +
                        "       r.charged_amount AS Charged, " +
                        "       CASE WHEN r.manually_expired_at IS NOT NULL THEN 'Manually expired' " +
                        "            WHEN r.expire_time <= GETDATE() THEN 'Expired' " +
                        "            ELSE 'Unexpired' END AS [Link Status] " +
                        "FROM Rental AS r " +
                        "JOIN Customer AS c ON c.customer_id = r.customer_id " +
                        "JOIN Movie AS m ON m.movie_id = r.movie_id " +
                        "JOIN Employee AS e ON e.employee_id = r.employee_id " +
                        "WHERE m.movie_type = @type " +
                        "ORDER BY r.rental_at DESC, r.rental_id",
                        Db.P("@type", SqlDbType.VarChar, 20, cboType.Text));
                    break;

                case 4:
                    // Report 5: employees who processed the most rentals (ties share a rank).
                    dgvReport.DataSource = Db.Query(
                        "SELECT DENSE_RANK() OVER (ORDER BY COUNT(r.rental_id) DESC) AS [Rank], " +
                        "       e.employee_id AS [Employee ID], e.first_name AS [First Name], " +
                        "       e.last_name AS [Last Name], COUNT(r.rental_id) AS [Rentals Processed], " +
                        "       CAST(COALESCE(SUM(r.charged_amount), 0) AS DECIMAL(10,2)) AS [Revenue] " +
                        "FROM Employee AS e LEFT JOIN Rental AS r ON r.employee_id = e.employee_id " +
                        "GROUP BY e.employee_id, e.first_name, e.last_name " +
                        "ORDER BY [Rank], e.employee_id");
                    break;
            }
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                "Could not run the report: " + ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
