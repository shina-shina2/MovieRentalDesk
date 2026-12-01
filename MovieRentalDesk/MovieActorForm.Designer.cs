namespace MovieRentalDesk;

partial class MovieActorForm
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
        lblMovie = new Label();
        cboMovie = new ComboBox();
        dgvCast = new DataGridView();
        lblActor = new Label();
        cboActor = new ComboBox();
        lblRole = new Label();
        cboRole = new ComboBox();
        btnAdd = new Button();
        btnRemove = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvCast).BeginInit();
        SuspendLayout();
        //
        // lblMovie
        //
        lblMovie.AutoSize = true;
        lblMovie.Location = new Point(16, 20);
        lblMovie.Name = "lblMovie";
        lblMovie.Size = new Size(44, 15);
        lblMovie.TabIndex = 0;
        lblMovie.Text = "Movie:";
        //
        // cboMovie
        //
        cboMovie.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMovie.FormattingEnabled = true;
        cboMovie.Location = new Point(70, 16);
        cboMovie.Name = "cboMovie";
        cboMovie.Size = new Size(300, 23);
        cboMovie.TabIndex = 1;
        cboMovie.SelectedIndexChanged += cboMovie_SelectedIndexChanged;
        //
        // dgvCast
        //
        dgvCast.AllowUserToAddRows = false;
        dgvCast.AllowUserToDeleteRows = false;
        dgvCast.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvCast.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCast.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCast.Location = new Point(16, 52);
        dgvCast.MultiSelect = false;
        dgvCast.Name = "dgvCast";
        dgvCast.ReadOnly = true;
        dgvCast.RowHeadersVisible = false;
        dgvCast.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCast.Size = new Size(608, 230);
        dgvCast.TabIndex = 2;
        //
        // lblActor
        //
        lblActor.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblActor.AutoSize = true;
        lblActor.Location = new Point(16, 304);
        lblActor.Name = "lblActor";
        lblActor.Size = new Size(40, 15);
        lblActor.TabIndex = 3;
        lblActor.Text = "Actor:";
        //
        // cboActor
        //
        cboActor.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        cboActor.DropDownStyle = ComboBoxStyle.DropDownList;
        cboActor.FormattingEnabled = true;
        cboActor.Location = new Point(62, 300);
        cboActor.Name = "cboActor";
        cboActor.Size = new Size(210, 23);
        cboActor.TabIndex = 4;
        //
        // lblRole
        //
        lblRole.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblRole.AutoSize = true;
        lblRole.Location = new Point(288, 304);
        lblRole.Name = "lblRole";
        lblRole.Size = new Size(33, 15);
        lblRole.TabIndex = 5;
        lblRole.Text = "Role:";
        //
        // cboRole
        //
        cboRole.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        cboRole.FormattingEnabled = true;
        cboRole.Items.AddRange(new object[] { "Lead", "Support" });
        cboRole.Location = new Point(328, 300);
        cboRole.MaxLength = 100;
        cboRole.Name = "cboRole";
        cboRole.Size = new Size(120, 23);
        cboRole.TabIndex = 6;
        //
        // btnAdd
        //
        btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnAdd.Location = new Point(464, 299);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(70, 25);
        btnAdd.TabIndex = 7;
        btnAdd.Text = "Add";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        //
        // btnRemove
        //
        btnRemove.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnRemove.Location = new Point(542, 299);
        btnRemove.Name = "btnRemove";
        btnRemove.Size = new Size(82, 25);
        btnRemove.TabIndex = 8;
        btnRemove.Text = "Remove";
        btnRemove.UseVisualStyleBackColor = true;
        btnRemove.Click += btnRemove_Click;
        //
        // MovieActorForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(640, 340);
        Controls.Add(btnRemove);
        Controls.Add(btnAdd);
        Controls.Add(cboRole);
        Controls.Add(lblRole);
        Controls.Add(cboActor);
        Controls.Add(lblActor);
        Controls.Add(dgvCast);
        Controls.Add(cboMovie);
        Controls.Add(lblMovie);
        MinimumSize = new Size(656, 300);
        Name = "MovieActorForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Movie-Actor";
        Load += MovieActorForm_Load;
        ((System.ComponentModel.ISupportInitialize)dgvCast).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblMovie;
    private ComboBox cboMovie;
    private DataGridView dgvCast;
    private Label lblActor;
    private ComboBox cboActor;
    private Label lblRole;
    private ComboBox cboRole;
    private Button btnAdd;
    private Button btnRemove;
}
