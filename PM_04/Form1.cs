namespace PM_04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcNetPay_Click(object sender, EventArgs e)
        {
            // validation
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter a contractor name.", "Validation Error");
                return;
            }
            if (!double.TryParse(txtHoursWorked.Text, out double hoursWorked) || hoursWorked < 0)
            {
                MessageBox.Show("Please enter a valid, non-negative number for hours worked.", "Validation Error");
                return;
            }
            if (!int.TryParse(txtNumOfDependants.Text, out int numOfDependants) || numOfDependants < 0 || numOfDependants > 10)
            {
                MessageBox.Show("Please enter a valid number of dependents between 0 and 10.", "Validation Error");
                return;
            }

            PayrollCalculator calculator = new PayrollCalculator();

            // calculations     
            double grossPay = calculator.CalculateGrossPay(hoursWorked);
            double uifDeduction = calculator.CalculateUIF(grossPay);
            double membershipFee = calculator.CalculateMembershipFee(grossPay);
            double payeDeduction = calculator.CalculatePAYE(grossPay, numOfDependants);

            double totalDeductions = uifDeduction + payeDeduction + membershipFee;
            double netPay = calculator.CalculateNetPay(grossPay, uifDeduction, payeDeduction, membershipFee);

            // outputs
            txtGrossPay.Text = grossPay.ToString("N2");
            txtPayeDeduction.Text = payeDeduction.ToString("N2");
            txtUifDeduction.Text = uifDeduction.ToString("N2");
            txtMembershipFee.Text = membershipFee.ToString("N2");
            txtTtoalDeductions.Text = totalDeductions.ToString("N2");
            txtNetPay.Text = netPay.ToString("N2");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtHoursWorked.Clear();
            txtNumOfDependants.Clear();
            txtGrossPay.Clear();
            txtPayeDeduction.Clear();
            txtUifDeduction.Clear();
            txtMembershipFee.Clear();
            txtTtoalDeductions.Clear();
            txtNetPay.Clear();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
