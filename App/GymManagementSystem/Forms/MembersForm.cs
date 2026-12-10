using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using GymManagementSystem.Data;

namespace GymManagementSystem.Forms
{
    public partial class MembersForm : Form
    {
        private int _selectedMemberId = -1;

        public MembersForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            txtSearch = new TextBox();
            dgvMembers = new DataGridView();
            txtFullName = new TextBox();
            cmbGender = new ComboBox();
            dtpDob = new DateTimePicker();
            txtPhone = new TextBox();
            txtAddress = new TextBox();
            txtEmail = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            ((ISupportInitialize)dgvMembers).BeginInit();
            SuspendLayout();
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(192, 18);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by Name or Phone...";
            txtSearch.Size = new Size(300, 31);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // dgvMembers
            // 
            dgvMembers.AllowUserToAddRows = false;
            dgvMembers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dgvMembers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMembers.Location = new Point(12, 67);
            dgvMembers.MultiSelect = false;
            dgvMembers.Name = "dgvMembers";
            dgvMembers.ReadOnly = true;
            dgvMembers.RowHeadersVisible = false;
            dgvMembers.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            dgvMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMembers.Size = new Size(705, 395);
            dgvMembers.TabIndex = 1;
            dgvMembers.CellClick += dgvMembers_CellClick;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(798, 12);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "Full Name";
            txtFullName.Size = new Size(268, 31);
            txtFullName.TabIndex = 2;
            // 
            // cmbGender
            // 
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female" });
            cmbGender.Location = new Point(808, 284);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(168, 33);
            cmbGender.TabIndex = 3;
            // 
            // dtpDob
            // 
            dtpDob.Format = DateTimePickerFormat.Short;
            dtpDob.Location = new Point(798, 126);
            dtpDob.Name = "dtpDob";
            dtpDob.Size = new Size(268, 31);
            dtpDob.TabIndex = 4;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(808, 225);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "Phone";
            txtPhone.Size = new Size(168, 31);
            txtPhone.TabIndex = 5;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(798, 67);
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = "Address";
            txtAddress.Size = new Size(268, 31);
            txtAddress.TabIndex = 6;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(808, 175);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email";
            txtEmail.Size = new Size(168, 31);
            txtEmail.TabIndex = 7;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(784, 333);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(954, 333);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(954, 398);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(784, 398);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 11;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // MembersForm
            // 
            ClientSize = new Size(1078, 544);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtEmail);
            Controls.Add(txtAddress);
            Controls.Add(txtPhone);
            Controls.Add(dtpDob);
            Controls.Add(cmbGender);
            Controls.Add(txtFullName);
            Controls.Add(dgvMembers);
            Controls.Add(txtSearch);
            Name = "MembersForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Members Management";
            Load += MembersForm_Load;
            ((ISupportInitialize)dgvMembers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox txtSearch;
        private DataGridView dgvMembers;
        private TextBox txtFullName;
        private ComboBox cmbGender;
        private DateTimePicker dtpDob;
        private TextBox txtPhone;
        private TextBox txtAddress;
        private TextBox txtEmail;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;

        // 1. تحميل البيانات عند فتح الفورم
        private void MembersForm_Load(object sender, EventArgs e)
        {
            if (cmbGender.Items.Count > 0) cmbGender.SelectedIndex = 0;
            LoadMembers();
        }

        // READ (Disconnected ADO.NET)
        private void LoadMembers(string search = "")
        {
            string query = @"
                SELECT MemberID, FullName, Gender, DateOfBirth, Phone, Email, JoinDate, Address
                FROM Member
                WHERE (@search = '' OR FullName LIKE @pattern OR Phone LIKE @pattern)
                ORDER BY MemberID DESC";

            DataTable dt = DbHelper.ExecuteQuery(query,
                new SqlParameter("@search", search),
                new SqlParameter("@pattern", $"%{search}%"));

            dgvMembers.DataSource = dt;
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            LoadMembers(txtSearch.Text.Trim());
        }

        private void dgvMembers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvMembers.Rows[e.RowIndex];
            _selectedMemberId = Convert.ToInt32(row.Cells["MemberID"].Value);
            txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
            cmbGender.SelectedItem = row.Cells["Gender"].Value?.ToString() ?? "Male";

            if (row.Cells["DateOfBirth"].Value != DBNull.Value)
                dtpDob.Value = Convert.ToDateTime(row.Cells["DateOfBirth"].Value);

            txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
            txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
            txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
        }

        // 2. CREATE (Parameterized INSERT)
        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Full Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = @"
                    INSERT INTO Member (FullName, Gender, DateOfBirth, Phone, Email, Address)
                    VALUES (@FullName, @Gender, @Dob, @Phone, @Email, @Address)";

                DbHelper.ExecuteNonQuery(query,
                    new SqlParameter("@FullName", txtFullName.Text.Trim()),
                    new SqlParameter("@Gender", cmbGender.SelectedItem?.ToString() ?? "Male"),
                    new SqlParameter("@Dob", dtpDob.Value.Date),
                    new SqlParameter("@Phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? DBNull.Value : txtPhone.Text.Trim()),
                    new SqlParameter("@Email", string.IsNullOrWhiteSpace(txtEmail.Text) ? DBNull.Value : txtEmail.Text.Trim()),
                    new SqlParameter("@Address", string.IsNullOrWhiteSpace(txtAddress.Text) ? DBNull.Value : txtAddress.Text.Trim()));

                MessageBox.Show("Member added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadMembers(txtSearch.Text.Trim());
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("This Email already exists. Please enter a unique email.", "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 3. UPDATE (Parameterized UPDATE)
        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedMemberId == -1)
            {
                MessageBox.Show("Select a member from the table first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = @"
                    UPDATE Member
                    SET FullName = @FullName, Gender = @Gender, DateOfBirth = @Dob,
                        Phone = @Phone, Email = @Email, Address = @Address
                    WHERE MemberID = @Id";

                DbHelper.ExecuteNonQuery(query,
                    new SqlParameter("@FullName", txtFullName.Text.Trim()),
                    new SqlParameter("@Gender", cmbGender.SelectedItem?.ToString() ?? "Male"),
                    new SqlParameter("@Dob", dtpDob.Value.Date),
                    new SqlParameter("@Phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? DBNull.Value : txtPhone.Text.Trim()),
                    new SqlParameter("@Email", string.IsNullOrWhiteSpace(txtEmail.Text) ? DBNull.Value : txtEmail.Text.Trim()),
                    new SqlParameter("@Address", string.IsNullOrWhiteSpace(txtAddress.Text) ? DBNull.Value : txtAddress.Text.Trim()),
                    new SqlParameter("@Id", _selectedMemberId));

                MessageBox.Show("Member updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadMembers(txtSearch.Text.Trim());
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("This Email already belongs to another member.", "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 4. DELETE (Multi-Table Atomic SqlTransaction)
        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedMemberId == -1)
            {
                MessageBox.Show("Select a member to delete first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Delete member #{_selectedMemberId} and ALL related records (Payments, Memberships, Attendance, Classes, Machine Usage)?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            using (SqlConnection conn = DbHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    try
                    {
                        string[] deleteCommands =
                        {
                            "DELETE FROM Payment WHERE MembershipID IN (SELECT MembershipID FROM Membership WHERE MemberID = @Id)",
                            "DELETE FROM Membership WHERE MemberID = @Id",
                            "DELETE FROM Gym_Attendance WHERE MemberID = @Id",
                            "DELETE FROM Member_Class WHERE MemberID = @Id",
                            "DELETE FROM Member_Machine WHERE MemberID = @Id",
                            "DELETE FROM Member WHERE MemberID = @Id"
                        };

                        foreach (string sql in deleteCommands)
                        {
                            using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@Id", _selectedMemberId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        MessageBox.Show("Member and related records deleted cleanly!", "Transaction Committed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearFields();
                        LoadMembers(txtSearch.Text.Trim());
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        MessageBox.Show("Delete failed and was rolled back:\n" + ex.Message, "Transaction Rolled Back", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            _selectedMemberId = -1;
            txtFullName.Clear();
            if (cmbGender.Items.Count > 0) cmbGender.SelectedIndex = 0;
            dtpDob.Value = new DateTime(2000, 1, 1);
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
        }
    }
}