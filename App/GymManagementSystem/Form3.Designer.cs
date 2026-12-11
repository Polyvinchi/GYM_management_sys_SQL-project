namespace GymManagementSystem
{
    partial class SubscriptionsForm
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
            tableLayoutPanel1 = new TableLayoutPanel();
            dgvSubscriptions = new DataGridView();
            tableLayoutPanel2 = new TableLayoutPanel();
            label1 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            cmbMember = new ComboBox();
            cmbPlan = new ComboBox();
            cmbPaymentStatus = new ComboBox();
            dtpStartDate = new DateTimePicker();
            dtpEndDate = new DateTimePicker();
            txtAmount = new TextBox();
            cmbPaymentMethod = new ComboBox();
            btnSubscribe = new Button();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSubscriptions).BeginInit();
            tableLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(dgvSubscriptions, 0, 0);
            tableLayoutPanel1.Location = new Point(12, 12);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(672, 549);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // dgvSubscriptions
            // 
            dgvSubscriptions.AllowUserToAddRows = false;
            dgvSubscriptions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSubscriptions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgvSubscriptions.BackgroundColor = Color.White;
            dgvSubscriptions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSubscriptions.Location = new Point(3, 3);
            dgvSubscriptions.MultiSelect = false;
            dgvSubscriptions.Name = "dgvSubscriptions";
            dgvSubscriptions.ReadOnly = true;
            dgvSubscriptions.RowHeadersWidth = 51;
            dgvSubscriptions.RowTemplate.Height = 24;
            dgvSubscriptions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSubscriptions.Size = new Size(666, 543);
            dgvSubscriptions.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38.42105F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 61.57895F));
            tableLayoutPanel2.Controls.Add(label1, 0, 0);
            tableLayoutPanel2.Controls.Add(label7, 0, 6);
            tableLayoutPanel2.Controls.Add(label6, 0, 5);
            tableLayoutPanel2.Controls.Add(label5, 0, 4);
            tableLayoutPanel2.Controls.Add(label4, 0, 3);
            tableLayoutPanel2.Controls.Add(label3, 0, 2);
            tableLayoutPanel2.Controls.Add(label2, 0, 1);
            tableLayoutPanel2.Controls.Add(cmbMember, 1, 0);
            tableLayoutPanel2.Controls.Add(cmbPlan, 1, 1);
            tableLayoutPanel2.Controls.Add(cmbPaymentStatus, 1, 6);
            tableLayoutPanel2.Controls.Add(dtpStartDate, 1, 2);
            tableLayoutPanel2.Controls.Add(dtpEndDate, 1, 3);
            tableLayoutPanel2.Controls.Add(txtAmount, 1, 4);
            tableLayoutPanel2.Controls.Add(cmbPaymentMethod, 1, 5);
            tableLayoutPanel2.Location = new Point(690, 12);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 7;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 35.76159F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 64.23841F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 65F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 63F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 53F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 43F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Size = new Size(380, 373);
            tableLayoutPanel2.TabIndex = 1;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(51, 0);
            label1.Name = "label1";
            label1.Size = new Size(91, 40);
            label1.TabIndex = 0;
            label1.Text = "Select Member";
            // 
            // label7
            // 
            label7.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label7.AutoSize = true;
            label7.Location = new Point(43, 336);
            label7.Name = "label7";
            label7.Size = new Size(99, 37);
            label7.TabIndex = 6;
            label7.Text = "Payment Status";
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Location = new Point(43, 293);
            label6.Name = "label6";
            label6.Size = new Size(99, 43);
            label6.TabIndex = 5;
            label6.Text = "Payment Method";
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Location = new Point(5, 240);
            label5.Name = "label5";
            label5.Size = new Size(137, 30);
            label5.TabIndex = 4;
            label5.Text = "Amount(EGP)";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Location = new Point(44, 177);
            label4.Name = "label4";
            label4.Size = new Size(98, 30);
            label4.TabIndex = 3;
            label4.Text = "End Date";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Location = new Point(37, 112);
            label3.Name = "label3";
            label3.Size = new Size(105, 30);
            label3.TabIndex = 2;
            label3.Text = "Start Date";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(28, 40);
            label2.Name = "label2";
            label2.Size = new Size(114, 30);
            label2.TabIndex = 1;
            label2.Text = "Select Plan";
            // 
            // cmbMember
            // 
            cmbMember.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbMember.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMember.FormattingEnabled = true;
            cmbMember.Location = new Point(203, 3);
            cmbMember.Name = "cmbMember";
            cmbMember.Size = new Size(174, 36);
            cmbMember.TabIndex = 7;
            // 
            // cmbPlan
            // 
            cmbPlan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbPlan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPlan.FormattingEnabled = true;
            cmbPlan.Location = new Point(203, 43);
            cmbPlan.Name = "cmbPlan";
            cmbPlan.Size = new Size(174, 36);
            cmbPlan.TabIndex = 8;
            // 
            // cmbPaymentStatus
            // 
            cmbPaymentStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbPaymentStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentStatus.FormattingEnabled = true;
            cmbPaymentStatus.Items.AddRange(new object[] { "Paid", "", "", "Partial", "", "", "Pending" });
            cmbPaymentStatus.Location = new Point(203, 339);
            cmbPaymentStatus.Name = "cmbPaymentStatus";
            cmbPaymentStatus.Size = new Size(174, 36);
            cmbPaymentStatus.TabIndex = 9;
            // 
            // dtpStartDate
            // 
            dtpStartDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpStartDate.Location = new Point(177, 115);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(200, 35);
            dtpStartDate.TabIndex = 10;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dtpEndDate.Format = DateTimePickerFormat.Short;
            dtpEndDate.Location = new Point(177, 180);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(200, 35);
            dtpEndDate.TabIndex = 11;
            // 
            // txtAmount
            // 
            txtAmount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtAmount.Location = new Point(203, 243);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(174, 35);
            txtAmount.TabIndex = 13;
            // 
            // cmbPaymentMethod
            // 
            cmbPaymentMethod.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaymentMethod.FormattingEnabled = true;
            cmbPaymentMethod.Items.AddRange(new object[] { "Cash", "Debit Card", "Credit Card", "Bank Transfer", "Wallet" });
            cmbPaymentMethod.Location = new Point(203, 296);
            cmbPaymentMethod.Name = "cmbPaymentMethod";
            cmbPaymentMethod.Size = new Size(174, 36);
            cmbPaymentMethod.TabIndex = 12;
            // 
            // btnSubscribe
            // 
            btnSubscribe.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSubscribe.BackColor = Color.SeaGreen;
            btnSubscribe.FlatAppearance.BorderSize = 0;
            btnSubscribe.FlatStyle = FlatStyle.Flat;
            btnSubscribe.ForeColor = Color.White;
            btnSubscribe.Location = new Point(690, 450);
            btnSubscribe.Name = "btnSubscribe";
            btnSubscribe.Size = new Size(377, 45);
            btnSubscribe.TabIndex = 2;
            btnSubscribe.Text = "Confirm Subscription & Pay";
            btnSubscribe.UseVisualStyleBackColor = false;
            // 
            // SubscriptionsForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1082, 573);
            Controls.Add(btnSubscribe);
            Controls.Add(tableLayoutPanel2);
            Controls.Add(tableLayoutPanel1);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(950, 550);
            Name = "SubscriptionsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GymManagementServer";
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSubscriptions).EndInit();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.DataGridView dgvSubscriptions;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbMember;
        private System.Windows.Forms.ComboBox cmbPlan;
        private System.Windows.Forms.ComboBox cmbPaymentStatus;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.ComboBox cmbPaymentMethod;
        private System.Windows.Forms.Button btnSubscribe;
    }
}