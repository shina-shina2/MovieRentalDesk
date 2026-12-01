namespace MovieRentalDesk;

partial class MovieForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        lblSearch = new Label();
        txtSearch = new TextBox();
        lblType = new Label();
        cboType = new ComboBox();
        btnSearch = new Button();
        lblActor = new Label();
        txtActor = new TextBox();
        dgvMovies = new DataGridView();
        grpEdit = new GroupBox();
        lblAddTitle = new Label();
        txtAddTitle = new TextBox();
        lblAddType = new Label();
        cboAddType = new ComboBox();
        lblYear = new Label();
        txtYear = new TextBox();
        chkAvailable = new CheckBox();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnMarkUnavailable = new Button();
        btnMarkAvailable = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvMovies).BeginInit();
        grpEdit.SuspendLayout();
        SuspendLayout();
        //
        // lblSearch
        //
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(16, 20);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(91, 15);
        lblSearch.TabIndex = 0;
        lblSearch.Text = "Title / keyword:";
        //
        // txtSearch
        //
        txtSearch.Location = new Point(112, 16);
        txtSearch.MaxLength = 100;
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(200, 23);
        txtSearch.TabIndex = 1;
        //
        // lblType
        //
        lblType.AutoSize = true;
        lblType.Location = new Point(328, 20);
        lblType.Name = "lblType";
        lblType.Size = new Size(34, 15);
        lblType.TabIndex = 2;
        lblType.Text = "Type:";
        //
        // cboType
        //
        cboType.DropDownStyle = ComboBoxStyle.DropDownList;
        cboType.FormattingEnabled = true;
        cboType.Location = new Point(368, 16);
        cboType.Name = "cboType";
        cboType.Size = new Size(140, 23);
        cboType.TabIndex = 3;
        //
        // btnSearch
        //
        btnSearch.Location = new Point(524, 15);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(80, 25);
        btnSearch.TabIndex = 4;
        btnSearch.Text = "Search";
        btnSearch.UseVisualStyleBackColor = true;
        btnSearch.Click += btnSearch_Click;
        //
        // lblActor
        //
        lblActor.AutoSize = true;
        lblActor.Location = new Point(16, 56);
        lblActor.Name = "lblActor";
        lblActor.Size = new Size(40, 15);
        lblActor.TabIndex = 5;
        lblActor.Text = "Actor:";
        //
        // txtActor
        //
        txtActor.Location = new Point(112, 52);
        txtActor.MaxLength = 100;
        txtActor.Name = "txtActor";
        txtActor.Size = new Size(200, 23);
        txtActor.TabIndex = 6;
        //
        // dgvMovies
        //
        dgvMovies.AllowUserToAddRows = false;
        dgvMovies.AllowUserToDeleteRows = false;
        dgvMovies.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dgvMovies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvMovies.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvMovies.Location = new Point(16, 88);
        dgvMovies.MultiSelect = false;
        dgvMovies.Name = "dgvMovies";
        dgvMovies.ReadOnly = true;
        dgvMovies.RowHeadersVisible = false;
        dgvMovies.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvMovies.Size = new Size(752, 220);
        dgvMovies.TabIndex = 7;
        dgvMovies.SelectionChanged += dgvMovies_SelectionChanged;
        //
        // grpEdit
        //
        grpEdit.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpEdit.Controls.Add(lblAddTitle);
        grpEdit.Controls.Add(txtAddTitle);
        grpEdit.Controls.Add(lblAddType);
        grpEdit.Controls.Add(cboAddType);
        grpEdit.Controls.Add(lblYear);
        grpEdit.Controls.Add(txtYear);
        grpEdit.Controls.Add(chkAvailable);
        grpEdit.Controls.Add(btnAdd);
        grpEdit.Controls.Add(btnUpdate);
        grpEdit.Controls.Add(btnMarkUnavailable);
        grpEdit.Controls.Add(btnMarkAvailable);
        grpEdit.Location = new Point(16, 324);
        grpEdit.Name = "grpEdit";
        grpEdit.Size = new Size(752, 150);
        grpEdit.TabIndex = 8;
        grpEdit.TabStop = false;
        grpEdit.Text = "Add a movie, or update the selected movie (click a row above first)";
        //
        // lblAddTitle
        //
        lblAddTitle.AutoSize = true;
        lblAddTitle.Location = new Point(16, 30);
        lblAddTitle.Name = "lblAddTitle";
        lblAddTitle.Size = new Size(35, 15);
        lblAddTitle.TabIndex = 0;
        lblAddTitle.Text = "Title*:";
        //
        // txtAddTitle
        //
        txtAddTitle.Location = new Point(100, 26);
        txtAddTitle.MaxLength = 100;
        txtAddTitle.Name = "txtAddTitle";
        txtAddTitle.Size = new Size(300, 23);
        txtAddTitle.TabIndex = 1;
        //
        // lblAddType
        //
        lblAddType.AutoSize = true;
        lblAddType.Location = new Point(424, 30);
        lblAddType.Name = "lblAddType";
        lblAddType.Size = new Size(34, 15);
        lblAddType.TabIndex = 2;
        lblAddType.Text = "Type:";
        //
        // cboAddType
        //
        cboAddType.DropDownStyle = ComboBoxStyle.DropDownList;
        cboAddType.FormattingEnabled = true;
        cboAddType.Items.AddRange(new object[] { "Comedy", "Drama", "Action", "Foreign" });
        cboAddType.Location = new Point(464, 26);
        cboAddType.Name = "cboAddType";
        cboAddType.Size = new Size(120, 23);
        cboAddType.TabIndex = 3;
        //
        // lblYear
        //
        lblYear.AutoSize = true;
        lblYear.Location = new Point(16, 66);
        lblYear.Name = "lblYear";
        lblYear.Size = new Size(80, 15);
        lblYear.TabIndex = 4;
        lblYear.Text = "Release year*:";
        //
        // txtYear
        //
        txtYear.Location = new Point(100, 62);
        txtYear.MaxLength = 4;
        txtYear.Name = "txtYear";
        txtYear.Size = new Size(80, 23);
        txtYear.TabIndex = 5;
        //
        // chkAvailable
        //
        chkAvailable.AutoSize = true;
        chkAvailable.Location = new Point(200, 65);
        chkAvailable.Name = "chkAvailable";
        chkAvailable.Size = new Size(76, 19);
        chkAvailable.TabIndex = 6;
        chkAvailable.Text = "Available";
        chkAvailable.UseVisualStyleBackColor = true;
        //
        // btnAdd
        //
        btnAdd.Location = new Point(600, 26);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(130, 25);
        btnAdd.TabIndex = 7;
        btnAdd.Text = "Add movie";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        //
        // btnUpdate
        //
        btnUpdate.Location = new Point(600, 60);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(130, 25);
        btnUpdate.TabIndex = 8;
        btnUpdate.Text = "Update selected";
        btnUpdate.UseVisualStyleBackColor = true;
        btnUpdate.Click += btnUpdate_Click;
        //
        // btnMarkUnavailable
        //
        btnMarkUnavailable.Location = new Point(16, 102);
        btnMarkUnavailable.Name = "btnMarkUnavailable";
        btnMarkUnavailable.Size = new Size(150, 28);
        btnMarkUnavailable.TabIndex = 9;
        btnMarkUnavailable.Text = "Mark unavailable";
        btnMarkUnavailable.UseVisualStyleBackColor = true;
        btnMarkUnavailable.Click += btnMarkUnavailable_Click;
        //
        // btnMarkAvailable
        //
        btnMarkAvailable.Location = new Point(178, 102);
        btnMarkAvailable.Name = "btnMarkAvailable";
        btnMarkAvailable.Size = new Size(150, 28);
        btnMarkAvailable.TabIndex = 10;
        btnMarkAvailable.Text = "Mark available";
        btnMarkAvailable.UseVisualStyleBackColor = true;
        btnMarkAvailable.Click += btnMarkAvailable_Click;
        //
        // MovieForm
        //
        AcceptButton = btnSearch;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(784, 490);
        Controls.Add(grpEdit);
        Controls.Add(dgvMovies);
        Controls.Add(txtActor);
        Controls.Add(lblActor);
        Controls.Add(btnSearch);
        Controls.Add(cboType);
        Controls.Add(lblType);
        Controls.Add(txtSearch);
        Controls.Add(lblSearch);
        MinimumSize = new Size(800, 530);
        Name = "MovieForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Movie";
        Load += MovieForm_Load;
        ((System.ComponentModel.ISupportInitialize)dgvMovies).EndInit();
        grpEdit.ResumeLayout(false);
        grpEdit.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblSearch;
    private TextBox txtSearch;
    private Label lblType;
    private ComboBox cboType;
    private Button btnSearch;
    private Label lblActor;
    private TextBox txtActor;
    private DataGridView dgvMovies;
    private GroupBox grpEdit;
    private Label lblAddTitle;
    private TextBox txtAddTitle;
    private Label lblAddType;
    private ComboBox cboAddType;
    private Label lblYear;
    private TextBox txtYear;
    private CheckBox chkAvailable;
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnMarkUnavailable;
    private Button btnMarkAvailable;
}
