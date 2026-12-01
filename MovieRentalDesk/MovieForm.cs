using System.Data;
using Microsoft.Data.SqlClient;

namespace MovieRentalDesk;

// Movie screen: search by title, by type and by actor, and add, update,
// mark unavailable (or available again) a movie. Clicking a row in the
// grid fills the box below with that movie.
public partial class MovieForm : Form
{
    public MovieForm()
    {
        InitializeComponent();
    }

    private void MovieForm_Load(object sender, EventArgs e)
    {
        // The first row means no filter. The types come from the Movie table.
        cboType.DisplayMember = "label";
        cboType.ValueMember = "movie_type";
        cboType.DataSource = Db.Query(
            "SELECT '' AS movie_type, '(All types)' AS label " +
            "UNION SELECT DISTINCT movie_type, movie_type FROM Movie " +
            "ORDER BY movie_type");

        cboAddType.SelectedIndex = 0;
        chkAvailable.Checked = true;

        LoadMovies();
    }

    private void LoadMovies()
    {
        dgvMovies.DataSource = Db.Query(
            "SELECT m.movie_id AS ID, m.title AS Title, m.movie_type AS Type, " +
            "       YEAR(m.release_year) AS [Release Year], m.is_available AS Available " +
            "FROM Movie AS m " +
            "WHERE m.title LIKE @pattern AND (@type = '' OR m.movie_type = @type) " +
            "  AND (@actor = '' OR EXISTS (SELECT 1 FROM Movie_Actor AS ma " +
            "       JOIN Actor AS a ON a.actor_id = ma.actor_id " +
            "       WHERE ma.movie_id = m.movie_id " +
            "         AND (a.first_name + N' ' + a.last_name LIKE @actorPattern " +
            "              OR a.last_name LIKE @actorPattern))) " +
            "ORDER BY m.title",
            Db.P("@pattern", SqlDbType.NVarChar, 102,
                 "%" + txtSearch.Text.Trim() + "%"),
            Db.P("@type", SqlDbType.VarChar, 20,
                 cboType.SelectedValue ?? ""),
            Db.P("@actor", SqlDbType.NVarChar, 100, txtActor.Text.Trim()),
            Db.P("@actorPattern", SqlDbType.NVarChar, 102,
                 "%" + txtActor.Text.Trim() + "%"));
    }

    private void btnSearch_Click(object sender, EventArgs e)
    {
        LoadMovies();
    }

    // Clicking a row fills the box below with that movie.
    private void dgvMovies_SelectionChanged(object sender, EventArgs e)
    {
        if (dgvMovies.CurrentRow == null)
            return;

        DataGridViewRow row = dgvMovies.CurrentRow;
        txtAddTitle.Text = Convert.ToString(row.Cells["Title"].Value);
        cboAddType.Text = Convert.ToString(row.Cells["Type"].Value);
        txtYear.Text = Convert.ToString(row.Cells["Release Year"].Value);
        chkAvailable.Checked = Convert.ToBoolean(row.Cells["Available"].Value);
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        string title = txtAddTitle.Text.Trim();
        string type = cboAddType.Text;
        string yearText = txtYear.Text.Trim();

        // 1. Check the fields first. The type list only has the four
        // types from CK_Movie_Type, so it is always valid.
        if (title == "" || yearText == "")
        {
            MessageBox.Show("Enter a title and a release year.");
            return;
        }
        if (title.Length > 100)
        {
            MessageBox.Show("The title can be up to 100 characters.");
            return;
        }
        if (!int.TryParse(yearText, out int year) || year < 1888 || year > DateTime.Now.Year + 1)
        {
            MessageBox.Show("Enter a release year, for example 2014.");
            return;
        }

        // The table stores a DATE, so a year is saved as January 1 of that year.
        DateTime releaseYear = new DateTime(year, 1, 1);

        // 2. Send the INSERT with parameters.
        try
        {
            Db.Execute(
                "INSERT INTO Movie (title, movie_type, is_available, release_year) " +
                "VALUES (@title, @type, @available, @year)",
                Db.P("@title", SqlDbType.NVarChar, 100, title),
                Db.P("@type", SqlDbType.VarChar, 20, type),
                Db.P("@available", SqlDbType.Bit, 1, chkAvailable.Checked),
                Db.P("@year", SqlDbType.Date, 3, releaseYear));

            MessageBox.Show("Added " + title + ".");
            txtAddTitle.Text = "";
            txtYear.Text = "";
            LoadMovies();                    // 3. Refresh the grid.
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            // CK_Movie_Type
            MessageBox.Show("The database rejected the movie type. Choose Comedy, Drama, Action or Foreign.");
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                "Could not add movie: " + ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        if (dgvMovies.CurrentRow == null)
        {
            MessageBox.Show("Select a movie in the list first.");
            return;
        }

        string title = txtAddTitle.Text.Trim();
        string type = cboAddType.Text;
        string yearText = txtYear.Text.Trim();

        // 1. Check the fields first, same as Add.
        if (title == "" || yearText == "")
        {
            MessageBox.Show("Enter a title and a release year.");
            return;
        }
        if (title.Length > 100)
        {
            MessageBox.Show("The title can be up to 100 characters.");
            return;
        }
        if (!int.TryParse(yearText, out int year) || year < 1888 || year > DateTime.Now.Year + 1)
        {
            MessageBox.Show("Enter a release year, for example 2014.");
            return;
        }

        DateTime releaseYear = new DateTime(year, 1, 1);
        int id = Convert.ToInt32(dgvMovies.CurrentRow.Cells["ID"].Value);

        // 2. Send the UPDATE with parameters.
        try
        {
            int rows = Db.Execute(
                "UPDATE Movie SET title = @title, movie_type = @type, " +
                "is_available = @available, release_year = @year WHERE movie_id = @id",
                Db.P("@title", SqlDbType.NVarChar, 100, title),
                Db.P("@type", SqlDbType.VarChar, 20, type),
                Db.P("@available", SqlDbType.Bit, 1, chkAvailable.Checked),
                Db.P("@year", SqlDbType.Date, 3, releaseYear),
                Db.P("@id", SqlDbType.Int, 4, id));

            if (rows == 0)
                MessageBox.Show("That movie no longer exists. Refresh the list and try again.");
            else
                MessageBox.Show("Updated " + title + ".");

            LoadMovies();                    // 3. Refresh the grid.
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            MessageBox.Show("The database rejected the movie type. Choose Comedy, Drama, Action or Foreign.");
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                "Could not update movie: " + ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnMarkUnavailable_Click(object sender, EventArgs e)
    {
        if (dgvMovies.CurrentRow == null)
        {
            MessageBox.Show("Select a movie in the list first.");
            return;
        }

        int id = Convert.ToInt32(dgvMovies.CurrentRow.Cells["ID"].Value);
        string title = Convert.ToString(dgvMovies.CurrentRow.Cells["Title"].Value);

        try
        {
            Db.Execute(
                "UPDATE Movie SET is_available = 0 WHERE movie_id = @id",
                Db.P("@id", SqlDbType.Int, 4, id));

            MessageBox.Show(title + " is now unavailable. It can no longer be rented.");
            LoadMovies();
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                "Could not change availability: " + ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnMarkAvailable_Click(object sender, EventArgs e)
    {
        if (dgvMovies.CurrentRow == null)
        {
            MessageBox.Show("Select a movie in the list first.");
            return;
        }

        int id = Convert.ToInt32(dgvMovies.CurrentRow.Cells["ID"].Value);
        string title = Convert.ToString(dgvMovies.CurrentRow.Cells["Title"].Value);

        try
        {
            Db.Execute(
                "UPDATE Movie SET is_available = 1 WHERE movie_id = @id",
                Db.P("@id", SqlDbType.Int, 4, id));

            MessageBox.Show(title + " is available again.");
            LoadMovies();
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                "Could not change availability: " + ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
