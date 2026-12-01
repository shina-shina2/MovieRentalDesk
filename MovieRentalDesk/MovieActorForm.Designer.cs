
namespace MovieRentalDesk;

partial class MovieActorForm
{
    private System.ComponentModel.IContainer components = null;

    private ComboBox cboMovie;
    private ComboBox cboActor;
    private TextBox cboRole;
    private DataGridView dgvCast;
    private Button btnAdd;
    private Button btnRemove;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            components?.Dispose();

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        cboMovie = new ComboBox();
        cboActor = new ComboBox();
        cboRole = new TextBox();
        dgvCast = new DataGridView();
        btnAdd = new Button();
        btnRemove = new Button();

        SuspendLayout();

        Text = "Movie-Actor Management";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(850, 500);

        var lblMovie = new Label
        {
            Text = "Movie:",
            Location = new Point(20, 22),
            AutoSize = true
        };

        cboMovie.Location = new Point(85, 18);
        cboMovie.Size = new Size(350, 25);
        cboMovie.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMovie.SelectedIndexChanged +=
            cboMovie_SelectedIndexChanged;

        dgvCast.Location = new Point(20, 60);
        dgvCast.Size = new Size(810, 290);
        dgvCast.Anchor = AnchorStyles.Top |
            AnchorStyles.Bottom |
            AnchorStyles.Left |
            AnchorStyles.Right;
        dgvCast.ReadOnly = true;
        dgvCast.AllowUserToAddRows = false;
        dgvCast.AllowUserToDeleteRows = false;
        dgvCast.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;
        dgvCast.MultiSelect = false;
        dgvCast.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        var lblActor = new Label
        {
            Text = "Actor:",
            Location = new Point(20, 375),
            AutoSize = true
        };

        cboActor.Location = new Point(85, 370);
        cboActor.Size = new Size(240, 25);
        cboActor.DropDownStyle = ComboBoxStyle.DropDownList;

        var lblRole = new Label
        {
            Text = "Role:",
            Location = new Point(345, 375),
            AutoSize = true
        };

        cboRole.Location = new Point(395, 370);
        cboRole.Size = new Size(155, 25);
        cboRole.MaxLength = 100;

        btnAdd.Text = "Add Actor";
        btnAdd.Location = new Point(570, 369);
        btnAdd.Size = new Size(110, 28);
        btnAdd.Click += btnAdd_Click;

        btnRemove.Text = "Remove Selected";
        btnRemove.Location = new Point(685, 369);
        btnRemove.Size = new Size(145, 28);
        btnRemove.Click += btnRemove_Click;

        Controls.AddRange(new Control[]
        {
            lblMovie, cboMovie, dgvCast,
            lblActor, cboActor, lblRole,
            cboRole, btnAdd, btnRemove
        });

        Load += MovieActorForm_Load;
        ResumeLayout(false);
        PerformLayout();
    }
}
