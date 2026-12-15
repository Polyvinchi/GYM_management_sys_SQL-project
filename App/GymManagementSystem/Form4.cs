using System;
using System.Windows.Forms;
using GymManagementSystem.Data;

namespace GymManagementSystem
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();

            btnLoadReport.Click += (s, e) => RunSelectedReport();
            cmbReportType.SelectedIndexChanged += (s, e) => RunSelectedReport();
        }

        private void ReportsForm_Load(object? sender, EventArgs e)
        {
            this.Text = "Gym Management - Business Reports";
            dgvReport.RowHeadersVisible = false;
            cmbReportType.DropDownWidth = 340; // Prevent long report titles from truncating

            if (cmbReportType.Items.Count > 0)
                cmbReportType.SelectedIndex = 0;
        }

        // Runs the selected analytical SQL report and binds results to the DataGridView
        private void RunSelectedReport()
        {
            if (cmbReportType.SelectedIndex < 0) return;

            string query = cmbReportType.SelectedIndex switch
            {
                // Q1: Active Members Directory (compares historical PriceAtPurchase vs current plan Price)
                0 => @"
                    SELECT m.MemberID, m.FullName, m.Phone, p.PlanName,
                           ms.StartDate, ms.EndDate, ms.PriceAtPurchase,
                           p.Price AS CurrentPlanPrice, ms.Status
                    FROM Member m
                    INNER JOIN Membership ms     ON m.MemberID = ms.MemberID
                    INNER JOIN Membership_Plan p ON ms.PlanID  = p.PlanID
                    WHERE ms.Status = N'Active'
                    ORDER BY ms.EndDate ASC;",

                // Q2: Member Financial & Class Engagement (5-table JOIN; pre-aggregated subqueries avoid fan-out)
                1 => @"
                    SELECT m.MemberID, m.FullName, p.PlanName,
                           ms.Status AS MembershipStatus,
                           ISNULL(pay_agg.TotalPaidAmount, 0) AS TotalPaidAmount,
                           ISNULL(cls_agg.RegisteredClassesCount, 0) AS RegisteredClassesCount
                    FROM Member m
                    INNER JOIN Membership ms     ON m.MemberID = ms.MemberID
                    INNER JOIN Membership_Plan p ON ms.PlanID  = p.PlanID
                    LEFT JOIN (
                        SELECT MembershipID, SUM(Amount) AS TotalPaidAmount
                        FROM Payment WHERE PaymentStatus = N'Paid'
                        GROUP BY MembershipID
                    ) pay_agg ON ms.MembershipID = pay_agg.MembershipID
                    LEFT JOIN (
                        SELECT MemberID, COUNT(ClassID) AS RegisteredClassesCount
                        FROM Member_Class GROUP BY MemberID
                    ) cls_agg ON m.MemberID = cls_agg.MemberID
                    WHERE ms.Status = N'Active'
                    ORDER BY TotalPaidAmount DESC, RegisteredClassesCount DESC;",

                // Q3: Revenue Breakdown by Payment Method & Status (COUNT, SUM, AVG grouped by method & status)
                2 => @"
                    SELECT PaymentMethod, PaymentStatus,
                           COUNT(PaymentID) AS TransactionsCount,
                           SUM(Amount)      AS TotalAmount,
                           AVG(Amount)      AS AvgTransactionAmount
                    FROM Payment
                    GROUP BY PaymentMethod, PaymentStatus
                    ORDER BY PaymentStatus, TotalAmount DESC;",

                // Q5: Gym Class Schedule & Available Seats (LEFT JOIN keeps classes with 0 enrollments)
                3 => @"
                    SELECT gc.ClassID, gc.ClassName, gc.BranchName,
                           gc.ClassDate, gc.StartTime, gc.EndTime,
                           t.FullName AS TrainerName, gc.Capacity,
                           COUNT(mc.MemberID) AS EnrolledCount,
                           (gc.Capacity - COUNT(mc.MemberID)) AS RemainingSeats
                    FROM Gym_Class gc
                    INNER JOIN Trainer t       ON gc.TrainerID = t.TrainerID
                    LEFT JOIN Member_Class mc  ON gc.ClassID   = mc.ClassID
                    GROUP BY gc.ClassID, gc.ClassName, gc.BranchName, gc.ClassDate,
                             gc.StartTime, gc.EndTime, t.FullName, gc.Capacity
                    ORDER BY EnrolledCount DESC, gc.ClassDate ASC;",

                // Q7: Equipment Maintenance Audit (oldest maintenance date first per branch)
                4 => @"
                    SELECT BranchName, MachineType, MachineName, Brand, Model,
                           MachineStatus, LastMaintenanceDate, Price
                    FROM Machine
                    WHERE MachineStatus IN (N'Maintenance', N'Out of Service')
                    ORDER BY BranchName, MachineStatus, LastMaintenanceDate ASC;",

                // Q10: Top 10 Most Active Members (excludes open sessions where CheckOutTime IS NULL)
                5 => @"
                    SELECT TOP 10
                           m.MemberID, m.FullName,
                           COUNT(ga.GymAttendanceID) AS TotalVisits,
                           AVG(DATEDIFF(MINUTE, ga.CheckInTime, ga.CheckOutTime)) AS AvgSessionMinutes,
                           MAX(ga.CheckInTime) AS LastVisitTime
                    FROM Member m
                    INNER JOIN Gym_Attendance ga ON m.MemberID = ga.MemberID
                    WHERE ga.CheckOutTime IS NOT NULL
                    GROUP BY m.MemberID, m.FullName
                    ORDER BY TotalVisits DESC, AvgSessionMinutes DESC;",

                _ => ""
            };

            if (string.IsNullOrEmpty(query)) return;

            try
            {
                dgvReport.DataSource = DbHelper.ExecuteQuery(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading report:\n" + ex.Message, "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}