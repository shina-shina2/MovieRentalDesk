using System.Data;
using Microsoft.Data.SqlClient;

namespace MovieRentalDesk;

// Movie-Actor screen: pick a movie, see its cast, add an actor with a role, or remove one.
public partial class MovieActorForm : Form
{
    public MovieActorForm()
    {
        InitializeComponent();
    }

    private void MovieActorForm_Load(object sender, EventArgs e)
    {
        cboMovie.DisplayMember = "title";
        cboMovie.ValueMember = "movie_id";
        cboMovie.DataSource = Db.Query("SELECT movie_id, title FROM Movie ORDER BY title");

        RefreshAll();
    }

    private void cboMovie_SelectedIndexChanged(object sender, EventArgs e)
    {
        RefreshAll();
    }

    private int? SelectedMovieId()
    {
        if (cboMovie.SelectedValue == null)
            return null;
        return Convert.ToInt32(cboMovie.SelectedValue);
    }

    private void RefreshAll()
    {
        LoadCast();
        LoadActorChoices();
    }

    // Cast of the selected movie.
    private void LoadCast()
    {
        int? movieId = SelectedMovieId();
        if (movieId == null)
            return;

        dgvCast.DataSource = Db.Query(
            "SELECT a.actor_id AS [Actor ID], a.first_name + N' ' + a.last_name AS Actor, " +
            "       ma.role_name AS Role " +
            "FROM Movie_Actor AS ma " +
            "JOIN Actor AS a ON a.actor_id = ma.actor_id " +
            "WHERE ma.movie_id = @movie " +
            "ORDER BY a.last_name, a.first_name",
            Db.P("@movie", SqlDbType.Int, 4, movieId.Value));
    }

    // All actors are listed on purpose, including ones already in this
    // movie's cast: picking one of those must be refused with a clear
    // message (PK_MovieActor), which is what the demo shows.
    private void LoadActorChoices()
    {
        cboActor.DisplayMember = "label";
        cboActor.ValueMember = "actor_id";
        cboActor.DataSource = Db.Query(
            "SELECT actor_id, first_name + N' ' + last_name AS label " +
            "FROM Actor " +
            "ORDER BY last_name, first_name");
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        int? movieId = SelectedMovieId();
        if (movieId == null)
        {
            MessageBox.Show("Choose a movie first.");
            return;
        }
        if (cboActor.SelectedValue == null)
        {
            MessageBox.Show("Choose an actor to add.");
            return;
        }

        string role = cboRole.Text.Trim();
        if (role == "")
        {
            MessageBox.Show("Enter the role (for example Lead or Support).");
            return;
        }
        if (role.Length > 100)
        {
            MessageBox.Show("The role can be up to 100 characters.");
            return;
        }

        int actorId = Convert.ToInt32(cboActor.SelectedValue);

        try
        {
            Db.Execute(
                "INSERT INTO Movie_Actor (movie_id, actor_id, role_name) " +
                "VALUES (@movie, @actor, @role)",
                Db.P("@movie", SqlDbType.Int, 4, movieId.Value),
                Db.P("@actor", SqlDbType.Int, 4, actorId),
                Db.P("@role", SqlDbType.NVarChar, 100, role));

            MessageBox.Show($"Added {cboActor.Text} to {cboMovie.Text} as {role}.");
            cboRole.Text = "";
            RefreshAll();
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
            // PK_MovieActor
            MessageBox.Show("That actor is already in this movie's cast.");
            RefreshAll();
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                "Could not add actor: " + ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private void btnRemove_Click(object sender, EventArgs e)
    {
        int? movieId = SelectedMovieId();
        if (movieId == null || dgvCast.CurrentRow == null)
        {
            MessageBox.Show("Select an actor in the cast list first.");
            return;
        }

        int actorId = Convert.ToInt32(dgvCast.CurrentRow.Cells["Actor ID"].Value);
        string name = Convert.ToString(dgvCast.CurrentRow.Cells["Actor"].Value);

        var answer = MessageBox.Show(
            $"Remove {name} from {cboMovie.Text}?", "Confirm",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes)
            return;

        try
        {
            Db.Execute(
                "DELETE FROM Movie_Actor WHERE movie_id = @movie AND actor_id = @actor",
                Db.P("@movie", SqlDbType.Int, 4, movieId.Value),
                Db.P("@actor", SqlDbType.Int, 4, actorId));
            RefreshAll();
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            // FK_ActorReview_Cast
            MessageBox.Show($"{name} can't be removed because a customer has already reviewed them in this movie.");
        }
        catch (SqlException ex)
        {
            MessageBox.Show(
                "Could not remove actor: " + ex.Message,
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
