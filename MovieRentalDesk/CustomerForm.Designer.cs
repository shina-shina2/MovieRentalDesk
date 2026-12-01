namespace MovieRentalDesk;

partial class CustomerForm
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
        btnSearch = new Button();
        btnShowAll = new Button();
        chkActiveOnly = new CheckBox();
        dgvCustomers = new DataGridView();
        grpAdd = new GroupBox();
        lblFirst = new Label();
        txtFirst = new TextBox();
        lblLast = new Label();
        txtLast = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblPhone = new Label();
        txtPhone = new TextBox();
        btnAdd = new Button();
        grpEdit = new GroupBox();
        lblEditFirst = new Label();
        txtEditFirst = new TextBox();
        lblEditLast = new Label();
        txtEditLast = new TextBox();
        lblEditEmail = new Label();
        txtEditEmail = new TextBox();
        lblEditPhone = new Label();
        txtEditPhone = new TextBox();
        btnUpdate = new Button();
        btnDeactivate = new Button();
        btnReactivate = new Button();
        lblBalance = new Label();
        ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
        grpAdd.SuspendLayout();
        grpEdit.SuspendLayout();
        SuspendLayout();
        //
        // lblSearch
        //
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(16, 20);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(48, 15);
        lblSearch.TabIndex = 0;
        lblSearch.Text = "Search:";
        //
        // txtSearch
        //
        txtSearch.Location = new Point(70, 16);
        txtSearch.MaxLength = 100;
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(200, 23);
        txtSearch.TabIndex = 1;
        //
        // btnSearch
        //
        btnSearch.Location = new Point(286, 15);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(80, 25);
        btnSearch.TabIndex = 2;
        btnSearch.Text = "Search";
        btnSearch.UseVisualStyleBackColor = true;
        btnSearch.Click += btnSearch_Click;
        //
        // btnShowAll
        //
        btnShowAll.Location = new Point(374, 15);
        btnShowAll.Name = "btnShowAll";
        btnShowAll.Size = new Size(80, 25);
        btnShowAll.TabIndex = 3;
        btnShowAll.Text = "Show all";
        btnShowAll.UseVisualStyleBackColor = true;
        btnShowAll.Click += btnShowAll_Click;
        //
        // chkActiveOnly
        //
        chkActiveOnly.AutoSize = true;
        chkActiveOnly.Location = new Point(470, 19);
        chkActiveOnly.Name = "chkActiveOnly";
        chkActiveOnly.Size = new Size(107, 19);
        chkActiveOnly.TabIndex = 4;
        chkActiveOnly.Text = "Active only";
        chkActiveOnly.UseVisualStyleBackColor = true;
        chkActiveOnly.CheckedChanged += chkActiveOnly_CheckedChanged;
        //
        // dgvCustomers
        //
        dgvCustomers.AllowUserToAddRows = false;
        dgvCustomers.AllowUserToDeleteRows = false;
        dgvCustomers.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCustomers.Location = new Point(16, 52);
        dgvCustomers.MultiSelect = false;
        dgvCustomers.Name = "dgvCustomers";
        dgvCustomers.ReadOnly = true;
        dgvCustomers.RowHeadersVisible = false;
        dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCustomers.Size = new Size(752, 220);
        dgvCustomers.TabIndex = 5;
        dgvCustomers.SelectionChanged += dgvCustomers_SelectionChanged;
        //
        // grpAdd
        //
        grpAdd.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpAdd.Controls.Add(lblFirst);
        grpAdd.Controls.Add(txtFirst);
        grpAdd.Controls.Add(lblLast);
        grpAdd.Controls.Add(txtLast);
        grpAdd.Controls.Add(lblEmail);
        grpAdd.Controls.Add(txtEmail);
        grpAdd.Controls.Add(lblPhone);
        grpAdd.Controls.Add(txtPhone);
        grpAdd.Controls.Add(btnAdd);
        grpAdd.Location = new Point(16, 288);
        grpAdd.Name = "grpAdd";
        grpAdd.Size = new Size(752, 120);
        grpAdd.TabIndex = 6;
        grpAdd.TabStop = false;
        grpAdd.Text = "Add a customer";
        //
        // lblFirst
        //
        lblFirst.AutoSize = true;
        lblFirst.Location = new Point(16, 30);
        lblFirst.Name = "lblFirst";
        lblFirst.Size = new Size(70, 15);
        lblFirst.TabIndex = 0;
        lblFirst.Text = "First name*:";
        //
        // txtFirst
        //
        txtFirst.Location = new Point(100, 26);
        txtFirst.MaxLength = 100;
        txtFirst.Name = "txtFirst";
        txtFirst.Size = new Size(220, 23);
        txtFirst.TabIndex = 1;
        //
        // lblLast
        //
        lblLast.AutoSize = true;
        lblLast.Location = new Point(344, 30);
        lblLast.Name = "lblLast";
        lblLast.Size = new Size(69, 15);
        lblLast.TabIndex = 2;
        lblLast.Text = "Last name*:";
        //
        // txtLast
        //
        txtLast.Location = new Point(424, 26);
        txtLast.MaxLength = 100;
        txtLast.Name = "txtLast";
        txtLast.Size = new Size(220, 23);
        txtLast.TabIndex = 3;
        //
        // lblEmail
        //
        lblEmail.AutoSize = true;
        lblEmail.Location = new Point(16, 66);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(44, 15);
        lblEmail.TabIndex = 4;
        lblEmail.Text = "Email*:";
        //
        // txtEmail
        //
        txtEmail.Location = new Point(100, 62);
        txtEmail.MaxLength = 255;
        txtEmail.Name = "txtEmail";
        txtEmail.Size = new Size(220, 23);
        txtEmail.TabIndex = 5;
        //
        // lblPhone
        //
        lblPhone.AutoSize = true;
        lblPhone.Location = new Point(344, 66);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(44, 15);
        lblPhone.TabIndex = 6;
        lblPhone.Text = "Phone:";
        //
        // txtPhone
        //
        txtPhone.Location = new Point(424, 62);
        txtPhone.MaxLength = 20;
        txtPhone.Name = "txtPhone";
        txtPhone.Size = new Size(220, 23);
        txtPhone.TabIndex = 7;
        //
        // btnAdd
        //
        btnAdd.Location = new Point(660, 26);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(80, 59);
        btnAdd.TabIndex = 8;
        btnAdd.Text = "Add";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        //
        // grpEdit
        //
        grpEdit.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        grpEdit.Controls.Add(lblEditFirst);
        grpEdit.Controls.Add(txtEditFirst);
        grpEdit.Controls.Add(lblEditLast);
        grpEdit.Controls.Add(txtEditLast);
        grpEdit.Controls.Add(lblEditEmail);
        grpEdit.Controls.Add(txtEditEmail);
        grpEdit.Controls.Add(lblEditPhone);
        grpEdit.Controls.Add(txtEditPhone);
        grpEdit.Controls.Add(btnUpdate);
        grpEdit.Controls.Add(btnDeactivate);
        grpEdit.Controls.Add(btnReactivate);
        grpEdit.Controls.Add(lblBalance);
        grpEdit.Location = new Point(16, 424);
        grpEdit.Name = "grpEdit";
        grpEdit.Size = new Size(752, 150);
        grpEdit.TabIndex = 7;
        grpEdit.TabStop = false;
        grpEdit.Text = "Update selected customer (click a row above first)";
        //
        // lblEditFirst
        //
        lblEditFirst.AutoSize = true;
        lblEditFirst.Location = new Point(16, 30);
        lblEditFirst.Name = "lblEditFirst";
        lblEditFirst.Size = new Size(70, 15);
        lblEditFirst.TabIndex = 0;
        lblEditFirst.Text = "First name*:";
        //
        // txtEditFirst
        //
        txtEditFirst.Location = new Point(100, 26);
        txtEditFirst.MaxLength = 100;
        txtEditFirst.Name = "txtEditFirst";
        txtEditFirst.Size = new Size(220, 23);
        txtEditFirst.TabIndex = 1;
        //
        // lblEditLast
        //
        lblEditLast.AutoSize = true;
        lblEditLast.Location = new Point(344, 30);
        lblEditLast.Name = "lblEditLast";
        lblEditLast.Size = new Size(69, 15);
        lblEditLast.TabIndex = 2;
        lblEditLast.Text = "Last name*:";
        //
        // txtEditLast
        //
        txtEditLast.Location = new Point(424, 26);
        txtEditLast.MaxLength = 100;
        txtEditLast.Name = "txtEditLast";
        txtEditLast.Size = new Size(220, 23);
        txtEditLast.TabIndex = 3;
        //
        // lblEditEmail
        //
        lblEditEmail.AutoSize = true;
        lblEditEmail.Location = new Point(16, 66);
        lblEditEmail.Name = "lblEditEmail";
        lblEditEmail.Size = new Size(44, 15);
        lblEditEmail.TabIndex = 4;
        lblEditEmail.Text = "Email*:";
        //
        // txtEditEmail
        //
        txtEditEmail.Location = new Point(100, 62);
        txtEditEmail.MaxLength = 255;
        txtEditEmail.Name = "txtEditEmail";
        txtEditEmail.Size = new Size(220, 23);
        txtEditEmail.TabIndex = 5;
        //
        // lblEditPhone
        //
        lblEditPhone.AutoSize = true;
        lblEditPhone.Location = new Point(344, 66);
        lblEditPhone.Name = "lblEditPhone";
        lblEditPhone.Size = new Size(44, 15);
        lblEditPhone.TabIndex = 6;
        lblEditPhone.Text = "Phone:";
        //
        // txtEditPhone
        //
        txtEditPhone.Location = new Point(424, 62);
        txtEditPhone.MaxLength = 20;
        txtEditPhone.Name = "txtEditPhone";
        txtEditPhone.Size = new Size(220, 23);
        txtEditPhone.TabIndex = 7;
        //
        // btnUpdate
        //
        btnUpdate.Location = new Point(660, 26);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(80, 59);
        btnUpdate.TabIndex = 8;
        btnUpdate.Text = "Update";
        btnUpdate.UseVisualStyleBackColor = true;
        btnUpdate.Click += btnUpdate_Click;
        //
        // btnDeactivate
        //
        btnDeactivate.Location = new Point(16, 102);
        btnDeactivate.Name = "btnDeactivate";
        btnDeactivate.Size = new Size(120, 28);
        btnDeactivate.TabIndex = 9;
        btnDeactivate.Text = "Deactivate";
        btnDeactivate.UseVisualStyleBackColor = true;
        btnDeactivate.Click += btnDeactivate_Click;
        //
        // btnReactivate
        //
        btnReactivate.Location = new Point(148, 102);
        btnReactivate.Name = "btnReactivate";
        btnReactivate.Size = new Size(120, 28);
        btnReactivate.TabIndex = 10;
        btnReactivate.Text = "Reactivate";
        btnReactivate.UseVisualStyleBackColor = true;
        btnReactivate.Click += btnReactivate_Click;
        //
        // lblBalance
        //
        lblBalance.AutoSize = true;
        lblBalance.Location = new Point(344, 109);
        lblBalance.Name = "lblBalance";
        lblBalance.Size = new Size(92, 15);
        lblBalance.TabIndex = 11;
        lblBalance.Text = "Balance owed: -";
        //
        // CustomerForm
        //
        AcceptButton = btnAdd;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(784, 590);
        Controls.Add(grpEdit);
        Controls.Add(grpAdd);
        Controls.Add(dgvCustomers);
        Controls.Add(chkActiveOnly);
        Controls.Add(btnShowAll);
        Controls.Add(btnSearch);
        Controls.Add(txtSearch);
        Controls.Add(lblSearch);
        MinimumSize = new Size(800, 630);
        Name = "CustomerForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Customer";
        Load += CustomerForm_Load;
        ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
        grpAdd.ResumeLayout(false);
        grpAdd.PerformLayout();
        grpEdit.ResumeLayout(false);
        grpEdit.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblSearch;
    private TextBox txtSearch;
    private Button btnSearch;
    private Button btnShowAll;
    private CheckBox chkActiveOnly;
    private DataGridView dgvCustomers;
    private GroupBox grpAdd;
    private Label lblFirst;
    private TextBox txtFirst;
    private Label lblLast;
    private TextBox txtLast;
    private Label lblEmail;
    private TextBox txtEmail;
    private Label lblPhone;
    private TextBox txtPhone;
    private Button btnAdd;
    private GroupBox grpEdit;
    private Label lblEditFirst;
    private TextBox txtEditFirst;
    private Label lblEditLast;
    private TextBox txtEditLast;
    private Label lblEditEmail;
    private TextBox txtEditEmail;
    private Label lblEditPhone;
    private TextBox txtEditPhone;
    private Button btnUpdate;
    private Button btnDeactivate;
    private Button btnReactivate;
    private Label lblBalance;
}
