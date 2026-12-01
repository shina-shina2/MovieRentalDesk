namespace MovieRentalDesk;

partial class RentalForm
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
        lblCustomer = new Label();
        cboCustomer = new ComboBox();
        lblMovie = new Label();
        cboMovie = new ComboBox();
        lblEmployee = new Label();
        cboEmployee = new ComboBox();
        btnCreate = new Button();
        chkActive = new CheckBox();
        lblActiveLinks = new Label();
        lblBalance = new Label();
        btnExpire = new Button();
        dgvRentals = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)dgvRentals).BeginInit();
        SuspendLayout();
        //
        // lblCustomer
        //
        lblCustomer.AutoSize = true;
        lblCustomer.Location = new Point(16, 20);
        lblCustomer.Name = "lblCustomer";
        lblCustomer.Size = new Size(62, 15);
        lblCustomer.TabIndex = 0;
        lblCustomer.Text = "Customer:";
        //
        // cboCustomer
        //
        cboCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCustomer.FormattingEnabled = true;
        cboCustomer.Location = new Point(84, 16);
        cboCustomer.Name = "cboCustomer";
        cboCustomer.Size = new Size(200, 23);
        cboCustomer.TabIndex = 1;
        cboCustomer.SelectedIndexChanged += cboCustomer_SelectedIndexChanged;
        //
        // lblMovie
        //
        lblMovie.AutoSize = true;
        lblMovie.Location = new Point(300, 20);
        lblMovie.Name = "lblMovie";
        lblMovie.Size = new Size(44, 15);
        lblMovie.TabIndex = 2;
        lblMovie.Text = "Movie:";
        //
        // cboMovie
        //
        cboMovie.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMovie.FormattingEnabled = true;
        cboMovie.Location = new Point(350, 16);
        cboMovie.Name = "cboMovie";
        cboMovie.Size = new Size(210, 23);
        cboMovie.TabIndex = 3;
        //
        // lblEmployee
        //
        lblEmployee.AutoSize = true;
        lblEmployee.Location = new Point(576, 20);
        lblEmployee.Name = "lblEmployee";
        lblEmployee.Size = new Size(79, 15);
        lblEmployee.TabIndex = 4;
        lblEmployee.Text = "Processed by:";
        //
        // cboEmployee
        //
        cboEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
        cboEmployee.FormattingEnabled = true;
        cboEmployee.Location = new Point(662, 16);
        cboEmployee.Name = "cboEmployee";
        cboEmployee.Size = new Size(166, 23);
        cboEmployee.TabIndex = 5;
        //
        // btnCreate
        //
        btnCreate.Location = new Point(16, 52);
        btnCreate.Name = "btnCreate";
        btnCreate.Size = new Size(170, 25);
        btnCreate.TabIndex = 6;
        btnCreate.Text = "Create rental ($5.00)";
        btnCreate.UseVisualStyleBackColor = true;
        btnCreate.Click += btnCreate_Click;
        //
        // chkActive
        //
        chkActive.AutoSize = true;
        chkActive.Location = new Point(212, 56);
        chkActive.Name = "chkActive";
        chkActive.Size = new Size(130, 19);
        chkActive.TabIndex = 7;
        chkActive.Text = "Active links only";
        chkActive.UseVisualStyleBackColor = true;
        chkActive.CheckedChanged += chkActive_CheckedChanged;
        //
        // lblActiveLinks
        //
        lblActiveLinks.AutoSize = true;
        lblActiveLinks.Location = new Point(352, 57);
        lblActiveLinks.Name = "lblActiveLinks";
        lblActiveLinks.Size = new Size(85, 15);
        lblActiveLinks.TabIndex = 8;
        lblActiveLinks.Text = "Active links: -";
        //
        // lblBalance
        //
        lblBalance.AutoSize = true;
        lblBalance.Location = new Point(488, 57);
        lblBalance.Name = "lblBalance";
        lblBalance.Size = new Size(92, 15);
        lblBalance.TabIndex = 9;
        lblBalance.Text = "Balance owed: -";
        //
        // btnExpire
        //
        btnExpire.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnExpire.Location = new Point(668, 52);
        btnExpire.Name = "btnExpire";
        btnExpire.Size = new Size(160, 25);
        btnExpire.TabIndex = 10;
        btnExpire.Text = "Expire selected link now";
        btnExpire.UseVisualStyleBackColor = true;
        btnExpire.Click += btnExpire_Click;
        //
        // dgvRentals
        //
        dgvRentals.AllowUserToAddRows = false;
        dgvRentals.AllowUserToDeleteRows = false;
        dgvRentals.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvRentals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvRentals.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvRentals.Location = new Point(16, 92);
        dgvRentals.MultiSelect = false;
        dgvRentals.Name = "dgvRentals";
        dgvRentals.ReadOnly = true;
        dgvRentals.RowHeadersVisible = false;
        dgvRentals.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvRentals.Size = new Size(812, 340);
        dgvRentals.TabIndex = 11;
        //
        // RentalForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(844, 450);
        Controls.Add(dgvRentals);
        Controls.Add(btnExpire);
        Controls.Add(lblBalance);
        Controls.Add(lblActiveLinks);
        Controls.Add(chkActive);
        Controls.Add(btnCreate);
        Controls.Add(cboEmployee);
        Controls.Add(lblEmployee);
        Controls.Add(cboMovie);
        Controls.Add(lblMovie);
        Controls.Add(cboCustomer);
        Controls.Add(lblCustomer);
        MinimumSize = new Size(860, 300);
        Name = "RentalForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Rental";
        Load += RentalForm_Load;
        ((System.ComponentModel.ISupportInitialize)dgvRentals).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblCustomer;
    private ComboBox cboCustomer;
    private Label lblMovie;
    private ComboBox cboMovie;
    private Label lblEmployee;
    private ComboBox cboEmployee;
    private Button btnCreate;
    private CheckBox chkActive;
    private Label lblActiveLinks;
    private Label lblBalance;
    private Button btnExpire;
    private DataGridView dgvRentals;
}
