using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using GymManagementSystem.Data;

namespace GymManagementSystem
{
    public partial class HomeForm : Form
    {
        public HomeForm()
        {
            InitializeComponent();

            btnRefreshStats.Click += (s, e) => LoadDashboardStats();
        }

        private void HomeForm_Load(object? sender, EventArgs e)
        {
            // Adjust revenue label font so large totals fit inside the card
            label5.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label5.Location = new Point(20, 82);

            LoadDashboardStats();
        }

        // Loads live KPI cards using one shared connection and ExecuteScalar()
        private void LoadDashboardStats()
        {
            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    conn.Open();

                    // Total registered members
                    using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Member", conn))
                    {
                        lblTotalMembers.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString("N0");
                    }

                    // Currently active subscriptions
                    using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Membership WHERE Status = N'Active'", conn))
                    {
                        label2.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString("N0");
                    }

                    // Total paid revenue (ISNULL avoids DBNull if Payment table is empty)
                    using (var cmd = new SqlCommand("SELECT ISNULL(SUM(Amount), 0) FROM Payment WHERE PaymentStatus = N'Paid'", conn))
                    {
                        decimal totalRevenue = Convert.ToDecimal(cmd.ExecuteScalar());
                        label5.Text = $"{totalRevenue:N0} EGP";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard stats:\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Open child screens as modal dialogs, then refresh KPI stats on close
        private void btnOpenMembers_Click(object sender, EventArgs e)
        {
            using (var membersForm = new MemberForm())
            {
                membersForm.ShowDialog();
            }
            LoadDashboardStats();
        }

        private void btnOpenSubscriptions_Click(object sender, EventArgs e)
        {
            using (var subscriptionsForm = new SubscriptionsForm())
            {
                subscriptionsForm.ShowDialog();
            }
            LoadDashboardStats();
        }

        private void btnOpenReports_Click(object sender, EventArgs e)
        {
            using (var reportsForm = new ReportsForm())
            {
                reportsForm.ShowDialog();
            }
        }

        private void label4_Click(object sender, EventArgs e) { }
    }
}