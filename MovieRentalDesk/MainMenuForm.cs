
namespace MovieRentalDesk;

// One button for each employee screen.
public partial class MainMenuForm : Form
{
    public MainMenuForm()
    {
        InitializeComponent();
    }

    private void btnCustomer_Click(object sender, EventArgs e)
    {
        new CustomerForm().ShowDialog();
    }

    private void btnMovie_Click(object sender, EventArgs e)
    {
        new MovieForm().ShowDialog();
    }

    private void btnMovieActor_Click(object sender, EventArgs e)
    {
        new MovieActorForm().ShowDialog();
    }

    private void btnRental_Click(object sender, EventArgs e)
    {
        new RentalForm().ShowDialog();
    }

    private void btnReports_Click(object sender, EventArgs e)
    {
        new ReportsForm().ShowDialog();
    }
}
