namespace GymManagementSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var count = GymManagementSystem.Data.DbHelper.ExecuteScalar("SELECT COUNT(*) FROM Member");
            MessageBox.Show($"Connected! Total Members in GYM: {count}");
        }
    }
}
