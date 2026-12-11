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

            this.Load += HomeForm_Load;
            btnRefreshStats.Click += (s, e) => LoadDashboardStats();
        }

        private void HomeForm_Load(object? sender, EventArgs e)
        {
            // تظبيط سريع عشان رقم الإيرادات الكبير ميتقصش جوه الكارت
            label5.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label5.Location = new Point(20, 82);

            LoadDashboardStats();
        }

        private void LoadDashboardStats()
        {
            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    conn.Open();

                    // 1. إجمالي الأعضاء
                    using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Member", conn))
                    {
                        lblTotalMembers.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString("N0");
                    }

                    // 2. الاشتراكات النشطة
                    using (var cmd = new SqlCommand("SELECT COUNT(*) FROM Membership WHERE Status = N'Active'", conn))
                    {
                        label2.Text = Convert.ToInt32(cmd.ExecuteScalar()).ToString("N0");
                    }

                    // 3. إجمالي الإيرادات المدفوعة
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

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
    }
}