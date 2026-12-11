namespace GymManagementSystem
{
    partial class HomeForm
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
            btnRefreshStats = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel2 = new Panel();
            label5 = new Label();
            label4 = new Label();
            panel3 = new Panel();
            lblTotalMembers = new Label();
            label1 = new Label();
            panel1 = new Panel();
            label2 = new Label();
            label3 = new Label();
            tableLayoutPanel2 = new TableLayoutPanel();
            btnOpenMembers = new Button();
            btnOpenReports = new Button();
            btnOpenSubscriptions = new Button();
            tableLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // btnRefreshStats
            // 
            btnRefreshStats.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefreshStats.BackColor = Color.SlateGray;
            btnRefreshStats.FlatAppearance.BorderSize = 0;
            btnRefreshStats.FlatStyle = FlatStyle.Flat;
            btnRefreshStats.ForeColor = Color.White;
            btnRefreshStats.Location = new Point(935, 32);
            btnRefreshStats.Name = "btnRefreshStats";
            btnRefreshStats.Size = new Size(99, 41);
            btnRefreshStats.TabIndex = 0;
            btnRefreshStats.Text = "Refresh";
            btnRefreshStats.UseVisualStyleBackColor = false;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tableLayoutPanel1.Controls.Add(panel2, 2, 0);
            tableLayoutPanel1.Controls.Add(panel3, 0, 0);
            tableLayoutPanel1.Controls.Add(panel1, 1, 0);
            tableLayoutPanel1.Location = new Point(163, 178);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 161F));
            tableLayoutPanel1.Size = new Size(822, 160);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(555, 9);
            panel2.Margin = new Padding(7, 9, 7, 9);
            panel2.Name = "panel2";
            panel2.Size = new Size(260, 143);
            panel2.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(49, 78);
            label5.Name = "label5";
            label5.Size = new Size(53, 61);
            label5.TabIndex = 5;
            label5.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(54, 10);
            label4.Name = "label4";
            label4.Size = new Size(187, 30);
            label4.TabIndex = 4;
            label4.Text = "Total Paid Revenue";
            label4.Click += label4_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(lblTotalMembers);
            panel3.Controls.Add(label1);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(7, 9);
            panel3.Margin = new Padding(7, 9, 7, 9);
            panel3.Name = "panel3";
            panel3.Size = new Size(260, 143);
            panel3.TabIndex = 0;
            // 
            // lblTotalMembers
            // 
            lblTotalMembers.AutoSize = true;
            lblTotalMembers.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalMembers.Location = new Point(27, 78);
            lblTotalMembers.Name = "lblTotalMembers";
            lblTotalMembers.Size = new Size(53, 61);
            lblTotalMembers.TabIndex = 1;
            lblTotalMembers.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(41, 10);
            label1.Name = "label1";
            label1.Size = new Size(150, 30);
            label1.TabIndex = 0;
            label1.Text = "Total Members";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label3);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(281, 9);
            panel1.Margin = new Padding(7, 9, 7, 9);
            panel1.Name = "panel1";
            panel1.Size = new Size(260, 143);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(38, 78);
            label2.Name = "label2";
            label2.Size = new Size(53, 61);
            label2.TabIndex = 3;
            label2.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(43, 10);
            label3.Name = "label3";
            label3.Size = new Size(199, 30);
            label3.TabIndex = 2;
            label3.Text = "Active Subscriptions";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel2.ColumnCount = 3;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tableLayoutPanel2.Controls.Add(btnOpenMembers, 0, 0);
            tableLayoutPanel2.Controls.Add(btnOpenReports, 2, 0);
            tableLayoutPanel2.Controls.Add(btnOpenSubscriptions, 1, 0);
            tableLayoutPanel2.Location = new Point(163, 376);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 161F));
            tableLayoutPanel2.Size = new Size(822, 160);
            tableLayoutPanel2.TabIndex = 6;
            // 
            // btnOpenMembers
            // 
            btnOpenMembers.BackColor = Color.SteelBlue;
            btnOpenMembers.Dock = DockStyle.Fill;
            btnOpenMembers.FlatAppearance.BorderSize = 0;
            btnOpenMembers.FlatStyle = FlatStyle.Flat;
            btnOpenMembers.ForeColor = Color.White;
            btnOpenMembers.Location = new Point(7, 9);
            btnOpenMembers.Margin = new Padding(7, 9, 7, 9);
            btnOpenMembers.Name = "btnOpenMembers";
            btnOpenMembers.Size = new Size(260, 143);
            btnOpenMembers.TabIndex = 0;
            btnOpenMembers.Text = "Manage Members";
            btnOpenMembers.UseVisualStyleBackColor = false;
            btnOpenMembers.Click += btnOpenMembers_Click;
            // 
            // btnOpenReports
            // 
            btnOpenReports.BackColor = Color.SlateGray;
            btnOpenReports.Dock = DockStyle.Fill;
            btnOpenReports.FlatAppearance.BorderSize = 0;
            btnOpenReports.FlatStyle = FlatStyle.Flat;
            btnOpenReports.ForeColor = Color.White;
            btnOpenReports.Location = new Point(555, 9);
            btnOpenReports.Margin = new Padding(7, 9, 7, 9);
            btnOpenReports.Name = "btnOpenReports";
            btnOpenReports.Size = new Size(260, 143);
            btnOpenReports.TabIndex = 2;
            btnOpenReports.Text = "Business Reports";
            btnOpenReports.UseVisualStyleBackColor = false;
            btnOpenReports.Click += btnOpenReports_Click;
            // 
            // btnOpenSubscriptions
            // 
            btnOpenSubscriptions.BackColor = Color.SeaGreen;
            btnOpenSubscriptions.Dock = DockStyle.Fill;
            btnOpenSubscriptions.FlatAppearance.BorderSize = 0;
            btnOpenSubscriptions.FlatStyle = FlatStyle.Flat;
            btnOpenSubscriptions.ForeColor = Color.White;
            btnOpenSubscriptions.Location = new Point(281, 9);
            btnOpenSubscriptions.Margin = new Padding(7, 9, 7, 9);
            btnOpenSubscriptions.Name = "btnOpenSubscriptions";
            btnOpenSubscriptions.Size = new Size(260, 143);
            btnOpenSubscriptions.TabIndex = 1;
            btnOpenSubscriptions.Text = "Subscriptions & Payments";
            btnOpenSubscriptions.UseVisualStyleBackColor = false;
            btnOpenSubscriptions.Click += btnOpenSubscriptions_Click;
            // 
            // HomeForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1082, 578);
            Controls.Add(tableLayoutPanel2);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(btnRefreshStats);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(857, 625);
            Name = "HomeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gym Management System";
            Load += HomeForm_Load;
            tableLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnRefreshStats;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTotalMembers;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button btnOpenMembers;
        private System.Windows.Forms.Button btnOpenSubscriptions;
        private System.Windows.Forms.Button btnOpenReports;
    }
}

