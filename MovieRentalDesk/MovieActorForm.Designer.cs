
namespace MovieRentalDesk;

partial class MovieActorForm
{
    private System.ComponentModel.IContainer components = null;

    private Label lblMovie;
    private ComboBox cboMovie;
    private DataGridView dgvCast;
    private Label lblActor;
    private ComboBox cboActor;
    private Label lblRole;
    private TextBox cboRole;
    private Button btnAdd;
    private Button btnRemove;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblMovie = new Label();
        cboMovie = new ComboBox();
        dgvCast = new DataGridView();
        lblActor = new Label();
        cboActor = new ComboBox();
        lblRole = new Label();
        cboRole = new TextBox();
        btnAdd = new Button();
        btnRemove = new Button();

        ((System.ComponentModel.ISupportInitialize)dgvCast).BeginInit();
        SuspendLayout();

        // Movie label
        lblMovie.AutoSize = true;
        lblMovie.Location = new Point(20, 22);
        lblMovie.Text = "Movie:";

        // Movie dropdown
        cboMovie.Location = new Point(85, 18);
        cboMovie.Size = new Size(350, 25);
        cboMovie.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMovie.SelectedIndexChanged += cboMovie_SelectedIndexChanged;

        // Cast table
        dgvCast.Location = new Point(20, 60);
        dgvCast.Size = new Size(810, 290);
        dgvCast.Anchor = AnchorStyles.Top |
                         AnchorStyles.Bottom |
                         AnchorStyles.Left |
                         AnchorStyles.Right;
        dgvCast.ReadOnly = true;
        dgvCast.AllowUserToAddRows = false;
        dgvCast.AllowUserToDeleteRows = false;
        dgvCast.MultiSelect = false;
        dgvCast.RowHeadersVisible = false;
        dgvCast.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;
        dgvCast.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        // Actor label
        lblActor.AutoSize = true;
        lblActor.Location = new Point(20, 375);
        lblActor.Text = "Actor:";

        // Actor dropdown
        cboActor.Location = new Point(85, 370);
        cboActor.Size = new Size(240, 25);
        cboActor.DropDownStyle = ComboBoxStyle.DropDownList;

        // Role label
        lblRole.AutoSize = true;
        lblRole.Location = new Point(345, 375);
        lblRole.Text = "Role:";

        // Role textbox
        cboRole.Location = new Point(395, 370);
        cboRole.Size = new Size(155, 25);
        cboRole.MaxLength = 100;

        // Add actor button
        btnAdd.Text = "Add Actor";
        btnAdd.Location = new Point(570, 369);
        btnAdd.Size = new Size(110, 28);
        btnAdd.Click += btnAdd_Click;

        // Remove actor button
        btnRemove.Text = "Remove Selected";
        btnRemove.Location = new Point(685, 369);
        btnRemove.Size = new Size(145, 28);
        btnRemove.Click += btnRemove_Click;

        // Form setup
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(850, 500);
        MinimumSize = new Size(850, 450);
        Text = "Movie-Actor Management";
        StartPosition = FormStartPosition.CenterParent;

        // Add all controls to the form
        Controls.AddRange(new Control[]
        {
            lblMovie,
            cboMovie,
            dgvCast,
            lblActor,
            cboActor,
            lblRole,
            cboRole,
            btnAdd,
            btnRemove
        });

        Load += MovieActorForm_Load;

        ((System.ComponentModel.ISupportInitialize)dgvCast).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
}
