using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using GymManagementSystem.Data;

namespace GymManagementSystem
{
    public partial class MemberForm : Form
    {
        private int _selectedMemberId = -1;

        public MemberForm()
        {
            InitializeComponent();

            // Wire UI events
            txtSearch.TextChanged += txtSearch_TextChanged;
            dgvMembers.CellClick += dgvMembers_CellClick;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
        }

        private void MemberForm_Load(object sender, EventArgs e)
        {
            // Configure form controls
            this.Text = "Gym Management - Members";
            txtSearch.PlaceholderText = "Search by Name or Phone...";
            dgvMembers.RowHeadersVisible = false;
            dtpDob.Format = DateTimePickerFormat.Short;

            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.Items.Clear();
            cmbGender.Items.AddRange(new object[] { "Male", "Female" });
            cmbGender.SelectedIndex = 0;

            foreach (var btn in new[] { btnAdd, btnUpdate, btnDelete, btnClear })
            {
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
            }

            LoadMembers();
        }

        // Loads members with optional live search filter (parameterized to prevent SQL Injection)
        private void LoadMembers(string search = "")
        {
            try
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
            catch (Exception ex)
            {
                MessageBox.Show("Error loading members:\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            LoadMembers(txtSearch.Text.Trim());
        }

        // Populate input fields when a row is selected in the grid
        private void dgvMembers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvMembers.Rows[e.RowIndex];
            _selectedMemberId = Convert.ToInt32(row.Cells["MemberID"].Value);
            txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
            cmbGender.SelectedItem = row.Cells["Gender"].Value?.ToString() ?? "Male";

            if (row.Cells["DateOfBirth"].Value != null && row.Cells["DateOfBirth"].Value != DBNull.Value)
                dtpDob.Value = Convert.ToDateTime(row.Cells["DateOfBirth"].Value);

            txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
            txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
            txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
        }

        // Insert a new member (JoinDate defaults to today in SQL Server)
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
            // Handle UNIQUE constraint violation on Email (SQL Server error 2627 / 2601)
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("This Email already exists. Please enter a unique email.", "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Update the currently selected member
        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedMemberId == -1)
            {
                MessageBox.Show("Select a member from the table first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Full Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        // Cascading delete inside a SqlTransaction (child FK tables first, then Member)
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

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction tx = conn.BeginTransaction())
                    {
                        try
                        {
                            // Delete order respects FK dependencies: Payment -> Membership -> child logs -> Member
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
            catch (Exception ex)
            {
                MessageBox.Show("Database connection error:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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