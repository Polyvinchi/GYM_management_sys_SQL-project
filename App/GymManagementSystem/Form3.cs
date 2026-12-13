using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using GymManagementSystem.Data;

namespace GymManagementSystem
{
    public partial class SubscriptionsForm : Form
    {
        public SubscriptionsForm()
        {
            InitializeComponent();

            this.Load += SubscriptionsForm_Load;
            cmbPlan.SelectedIndexChanged += (s, e) => UpdatePlanCalculations();
            dtpStartDate.ValueChanged += (s, e) => UpdatePlanCalculations();
            btnSubscribe.Click += btnSubscribe_Click;
        }

        private void SubscriptionsForm_Load(object? sender, EventArgs e)
        {
            this.Text = "Gym Management - Subscriptions & Payments";
            dgvSubscriptions.RowHeadersVisible = false;

            // تنظيف القيم الفاضية اللي كانت في cmbPaymentStatus في الديزاين
            cmbPaymentStatus.Items.Clear();
            cmbPaymentStatus.Items.AddRange(new object[] { "Paid", "Partial", "Pending" });
            cmbPaymentStatus.SelectedIndex = 0;

            if (cmbPaymentMethod.Items.Count > 0)
                cmbPaymentMethod.SelectedIndex = 0;

            dtpStartDate.Value = DateTime.Today;

            LoadDropdowns();
            LoadSubscriptions();
        }

        private void LoadDropdowns()
        {
            try
            {
                // 1. تحميل الأعضاء
                DataTable dtMembers = DbHelper.ExecuteQuery(
                    "SELECT MemberID, CONCAT('#', MemberID, ' - ', FullName) AS DisplayName FROM Member ORDER BY MemberID DESC");
                cmbMember.DataSource = dtMembers;
                cmbMember.DisplayMember = "DisplayName";
                cmbMember.ValueMember = "MemberID";

                // 2. تحميل الباقات مع المدة والسعر
                DataTable dtPlans = DbHelper.ExecuteQuery(@"
                    SELECT PlanID, PlanName, DurationMonths, Price,
                           CONCAT(PlanName, ' (', DurationMonths, ' mo - ', Price, ' EGP)') AS PlanDisplay
                    FROM Membership_Plan
                    ORDER BY PlanID ASC");
                cmbPlan.DataSource = dtPlans;
                cmbPlan.DisplayMember = "PlanDisplay";
                cmbPlan.ValueMember = "PlanID";

                UpdatePlanCalculations();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading members or plans:\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdatePlanCalculations()
        {
            if (cmbPlan.SelectedItem is not DataRowView row) return;

            int durationMonths = Convert.ToInt32(row["DurationMonths"]);
            decimal price = Convert.ToDecimal(row["Price"]);

            dtpEndDate.Value = dtpStartDate.Value.Date.AddMonths(durationMonths);
            txtAmount.Text = price.ToString("0.00");
        }

        private void LoadSubscriptions()
        {
            try
            {
                string query = @"
                    SELECT TOP 150
                        ms.MembershipID,
                        m.FullName AS MemberName,
                        p.PlanName,
                        ms.StartDate,
                        ms.EndDate,
                        ms.PriceAtPurchase,
                        ms.Status AS MembershipStatus,
                        pay.Amount AS PaidAmount,
                        pay.PaymentMethod,
                        pay.PaymentStatus,
                        pay.PaymentDate
                    FROM Membership ms
                    INNER JOIN Member m           ON ms.MemberID = m.MemberID
                    INNER JOIN Membership_Plan p  ON ms.PlanID   = p.PlanID
                    LEFT JOIN Payment pay         ON ms.MembershipID = pay.MembershipID
                    ORDER BY ms.MembershipID DESC";

                dgvSubscriptions.DataSource = DbHelper.ExecuteQuery(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading subscriptions:\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSubscribe_Click(object? sender, EventArgs e)
        {
            if (cmbMember.SelectedValue == null || cmbPlan.SelectedItem is not DataRowView planRow)
            {
                MessageBox.Show("Please select both a member and a plan.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtAmount.Text.Trim(), out decimal paidAmount) || paidAmount <= 0)
            {
                MessageBox.Show("Please enter a valid payment amount greater than 0.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpEndDate.Value.Date <= dtpStartDate.Value.Date)
            {
                MessageBox.Show("End Date must be after Start Date.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int memberId = Convert.ToInt32(cmbMember.SelectedValue);
            int planId = Convert.ToInt32(planRow["PlanID"]);
            decimal priceAtPurchase = Convert.ToDecimal(planRow["Price"]);
            string paymentMethod = cmbPaymentMethod.SelectedItem?.ToString() ?? "Cash";
            string paymentStatus = cmbPaymentStatus.SelectedItem?.ToString() ?? "Paid";

            try
            {
                using (SqlConnection conn = DbHelper.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction tx = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1. تسجيل الاشتراك وجلب الـ MembershipID الجديد بـ SCOPE_IDENTITY()
                            string insertMembershipSql = @"
                                INSERT INTO Membership (PlanID, MemberID, StartDate, EndDate, PriceAtPurchase, Status)
                                VALUES (@PlanID, @MemberID, @StartDate, @EndDate, @PriceAtPurchase, N'Active');
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                            int newMembershipId;
                            using (SqlCommand cmdMembership = new SqlCommand(insertMembershipSql, conn, tx))
                            {
                                cmdMembership.Parameters.AddWithValue("@PlanID", planId);
                                cmdMembership.Parameters.AddWithValue("@MemberID", memberId);
                                cmdMembership.Parameters.AddWithValue("@StartDate", dtpStartDate.Value.Date);
                                cmdMembership.Parameters.AddWithValue("@EndDate", dtpEndDate.Value.Date);
                                cmdMembership.Parameters.AddWithValue("@PriceAtPurchase", priceAtPurchase);

                                newMembershipId = Convert.ToInt32(cmdMembership.ExecuteScalar());
                            }

                            // 2. تسجيل الدفعة المالية المرتبطة بنفس الاشتراك
                            string insertPaymentSql = @"
                                INSERT INTO Payment (MembershipID, Amount, PaymentDate, PaymentMethod, PaymentStatus)
                                VALUES (@MembershipID, @Amount, CAST(GETDATE() AS DATE), @PaymentMethod, @PaymentStatus);";

                            using (SqlCommand cmdPayment = new SqlCommand(insertPaymentSql, conn, tx))
                            {
                                cmdPayment.Parameters.AddWithValue("@MembershipID", newMembershipId);
                                cmdPayment.Parameters.AddWithValue("@Amount", paidAmount);
                                cmdPayment.Parameters.AddWithValue("@PaymentMethod", paymentMethod);
                                cmdPayment.Parameters.AddWithValue("@PaymentStatus", paymentStatus);
                                cmdPayment.ExecuteNonQuery();
                            }

                            tx.Commit();
                            MessageBox.Show(
                                $"Subscription #{newMembershipId} & Payment ({paidAmount:0.00} EGP) saved successfully!",
                                "Transaction Committed", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            LoadSubscriptions();
                        }
                        catch (Exception ex)
                        {
                            tx.Rollback();
                            MessageBox.Show("Transaction failed and was rolled back:\n" + ex.Message,
                                "Transaction Rolled Back", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection error:\n" + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}