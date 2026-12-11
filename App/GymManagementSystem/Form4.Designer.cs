namespace GymManagementSystem
{
    partial class ReportsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cmbReportType = new ComboBox();
            btnLoadReport = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            dgvReport = new DataGridView();
            label1 = new Label();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            SuspendLayout();
            // 
            // cmbReportType
            // 
            cmbReportType.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReportType.FormattingEnabled = true;
            cmbReportType.Items.AddRange(new object[] { "Active Members Directory", "Member Financial & Class Engagement", "Revenue Breakdown by Payment Method", "Gym Class Schedule & Available Seats", "Equipment Maintenance Audit", "Top 10 Most Active Members" });
            cmbReportType.Location = new Point(198, 13);
            cmbReportType.Name = "cmbReportType";
            cmbReportType.Size = new Size(121, 36);
            cmbReportType.TabIndex = 1;
            // 
            // btnLoadReport
            // 
            btnLoadReport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLoadReport.BackColor = Color.SteelBlue;
            btnLoadReport.FlatAppearance.BorderSize = 0;
            btnLoadReport.FlatStyle = FlatStyle.Flat;
            btnLoadReport.ForeColor = Color.White;
            btnLoadReport.Location = new Point(372, 12);
            btnLoadReport.Name = "btnLoadReport";
            btnLoadReport.Size = new Size(133, 47);
            btnLoadReport.TabIndex = 2;
            btnLoadReport.Text = "Run Report";
            btnLoadReport.UseVisualStyleBackColor = false;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(dgvReport, 0, 0);
            tableLayoutPanel1.Location = new Point(12, 65);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1058, 496);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgvReport.BackgroundColor = Color.White;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReport.Location = new Point(3, 3);
            dgvReport.MultiSelect = false;
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersWidth = 51;
            dgvReport.RowTemplate.Height = 24;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.Size = new Size(1052, 490);
            dgvReport.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(76, 16);
            label1.Name = "label1";
            label1.Size = new Size(125, 30);
            label1.TabIndex = 0;
            label1.Text = "Report type:";
            // 
            // ReportsForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1082, 573);
            Controls.Add(label1);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(btnLoadReport);
            Controls.Add(cmbReportType);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(950, 550);
            Name = "ReportsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GymManagementServer";
            Load += ReportsForm_Load;
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbReportType;
        private System.Windows.Forms.Button btnLoadReport;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.Label label1;
    }
}