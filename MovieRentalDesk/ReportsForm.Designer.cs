namespace MovieRentalDesk;

partial class ReportsForm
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
        btnReport1 = new Button();
        btnReport2 = new Button();
        btnReport3 = new Button();
        btnReport4 = new Button();
        btnReport5 = new Button();
        lblFrom = new Label();
        dtpFrom = new DateTimePicker();
        lblType = new Label();
        cboType = new ComboBox();
        dgvReport = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
        SuspendLayout();
        //
        // btnReport1
        //
        btnReport1.Location = new Point(16, 16);
        btnReport1.Name = "btnReport1";
        btnReport1.Size = new Size(142, 25);
        btnReport1.TabIndex = 0;
        btnReport1.Text = "1. Monthly income";
        btnReport1.UseVisualStyleBackColor = true;
        btnReport1.Click += btnReport1_Click;
        //
        // btnReport2
        //
        btnReport2.Location = new Point(164, 16);
        btnReport2.Name = "btnReport2";
        btnReport2.Size = new Size(142, 25);
        btnReport2.TabIndex = 1;
        btnReport2.Text = "2. Top customers";
        btnReport2.UseVisualStyleBackColor = true;
        btnReport2.Click += btnReport2_Click;
        //
        // btnReport3
        //
        btnReport3.Location = new Point(312, 16);
        btnReport3.Name = "btnReport3";
        btnReport3.Size = new Size(142, 25);
        btnReport3.TabIndex = 2;
        btnReport3.Text = "3. Most rented movies";
        btnReport3.UseVisualStyleBackColor = true;
        btnReport3.Click += btnReport3_Click;
        //
        // btnReport4
        //
        btnReport4.Location = new Point(460, 16);
        btnReport4.Name = "btnReport4";
        btnReport4.Size = new Size(142, 25);
        btnReport4.TabIndex = 3;
        btnReport4.Text = "4. Rentals by type";
        btnReport4.UseVisualStyleBackColor = true;
        btnReport4.Click += btnReport4_Click;
        //
        // btnReport5
        //
        btnReport5.Location = new Point(608, 16);
        btnReport5.Name = "btnReport5";
        btnReport5.Size = new Size(142, 25);
        btnReport5.TabIndex = 4;
        btnReport5.Text = "5. Top employees";
        btnReport5.UseVisualStyleBackColor = true;
        btnReport5.Click += btnReport5_Click;
        //
        // lblFrom
        //
        lblFrom.AutoSize = true;
        lblFrom.Location = new Point(16, 56);
        lblFrom.Name = "lblFrom";
        lblFrom.Size = new Size(36, 15);
        lblFrom.TabIndex = 5;
        lblFrom.Text = "From:";
        //
        // dtpFrom
        //
        dtpFrom.Format = DateTimePickerFormat.Short;
        dtpFrom.Location = new Point(58, 52);
        dtpFrom.Name = "dtpFrom";
        dtpFrom.Size = new Size(110, 23);
        dtpFrom.TabIndex = 6;
        //
        // lblType
        //
        lblType.AutoSize = true;
        lblType.Location = new Point(16, 56);
        lblType.Name = "lblType";
        lblType.Size = new Size(34, 15);
        lblType.TabIndex = 7;
        lblType.Text = "Type:";
        lblType.Visible = false;
        //
        // cboType
        //
        cboType.DropDownStyle = ComboBoxStyle.DropDownList;
        cboType.FormattingEnabled = true;
        cboType.Items.AddRange(new object[] { "Action", "Comedy", "Drama", "Foreign" });
        cboType.Location = new Point(58, 52);
        cboType.Name = "cboType";
        cboType.Size = new Size(110, 23);
        cboType.TabIndex = 8;
        cboType.Visible = false;
        //
        // dgvReport
        //
        dgvReport.AllowUserToAddRows = false;
        dgvReport.AllowUserToDeleteRows = false;
        dgvReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvReport.Location = new Point(16, 88);
        dgvReport.MultiSelect = false;
        dgvReport.Name = "dgvReport";
        dgvReport.ReadOnly = true;
        dgvReport.RowHeadersVisible = false;
        dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvReport.Size = new Size(734, 300);
        dgvReport.TabIndex = 9;
        //
        // ReportsForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(766, 404);
        Controls.Add(dgvReport);
        Controls.Add(cboType);
        Controls.Add(lblType);
        Controls.Add(dtpFrom);
        Controls.Add(lblFrom);
        Controls.Add(btnReport5);
        Controls.Add(btnReport4);
        Controls.Add(btnReport3);
        Controls.Add(btnReport2);
        Controls.Add(btnReport1);
        MinimumSize = new Size(782, 300);
        Name = "ReportsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Reports";
        Load += ReportsForm_Load;
        ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button btnReport1;
    private Button btnReport2;
    private Button btnReport3;
    private Button btnReport4;
    private Button btnReport5;
    private Label lblFrom;
    private DateTimePicker dtpFrom;
    private Label lblType;
    private ComboBox cboType;
    private DataGridView dgvReport;
}
