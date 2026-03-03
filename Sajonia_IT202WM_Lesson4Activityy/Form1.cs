using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sajonia_IT202WM_Lesson4Activityy
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
          
            CultureInfo peso = CultureInfo.GetCultureInfo("en-PH");

            double bp_rate, bp_hours, hi_rate, hi_hours, oi_rate, oi_hours;
            double sss_loan, pagibig_loan, savings_deposit, savings_loan, salary_loan, other_loan;

            try
            {
                // Safe parsing (prevents FormatException)
                double.TryParse(txtBasicRate.Text, out bp_rate);
                double.TryParse(txtBasicHours.Text, out bp_hours);
                double.TryParse(txtHonorRate.Text, out hi_rate);
                double.TryParse(txtHonorHours.Text, out hi_hours);
                double.TryParse(txtOtherRate.Text, out oi_rate);
                double.TryParse(txtOtherHours.Text, out oi_hours);

                double.TryParse(txtSSSLoan.Text, out sss_loan);
                double.TryParse(txtPagibigLoan.Text, out pagibig_loan);
                double.TryParse(txtFacultySavings.Text, out savings_deposit);
                double.TryParse(txtFacultyLoan.Text, out savings_loan);
                double.TryParse(txtSalaryLoan.Text, out salary_loan);
                double.TryParse(txtOtherLoan.Text, out other_loan); // FIXED

                // Income Computation
                double bp_total = bp_rate * bp_hours;
                double hi_total = hi_rate * hi_hours;
                double oi_total = oi_rate * oi_hours;
                double gross_income = bp_total + hi_total + oi_total;

                txtBasicTotal.Text = bp_total.ToString("C", peso);
                txtHonorTotal.Text = hi_total.ToString("C", peso);
                txtOtherTotal.Text = oi_total.ToString("C", peso);
                txtGrossIncome.Text = gross_income.ToString("C", peso);

                // Contributions
                double sss_cont = gross_income * 0.03;
                double ph_cont = gross_income * 0.01;
                double pagibig_cont = gross_income * 0.01;
                double tax = gross_income * 0.03;

                double mandatory_deductions = sss_cont + ph_cont + pagibig_cont + tax;

                double total_deduction = mandatory_deductions +
                                         sss_loan + pagibig_loan +
                                         savings_deposit + savings_loan +
                                         salary_loan + other_loan;

                double net_income = gross_income - total_deduction;

                // Display Contributions
                txtSSS.Text = sss_cont.ToString("C", peso);
                txtPhilHealth.Text = ph_cont.ToString("C", peso);
                txtPagibig.Text = pagibig_cont.ToString("C", peso); // FIXED (was missing)
                txtTax.Text = tax.ToString("C", peso);

                // Display Totals
                txtTotalDeduction.Text = total_deduction.ToString("C", peso); // FIXED
                txtNetIncome.Text = net_income.ToString("C", peso);
            }
            catch
            {
                MessageBox.Show("Unexpected error occurred. Please check inputs.");
            }
        }
            
        private void txtRateHR1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Please enter valid numeric values for rates and hours.");
            txtBasicRate.Clear();
            txtBasicHours.Clear();
            txtBasicTotal.Clear();
            txtHonorRate.Clear();
            txtHonorHours.Clear();
            txtHonorRate.Clear();
            txtOtherRate.Clear();
            txtOtherHours.Clear();
            txtOtherTotal.Clear();
            txtSSS.Clear();
            txtPhilHealth.Clear();
            txtTax.Clear();
            txtGrossIncome.Clear();
            txtNetIncome.Clear();
            txtSSSLoan.Text = "0.00";
            txtPagibigLoan.Text = "0.00";
            txtFacultySavings.Text = "0.00";
            txtFacultyLoan.Text = "0.00";
            txtSalaryLoan.Text = "0.00";

        }

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Printing Payslip.... (Simulation)");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Previewing Payslip.... (Simulation)");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Please enter valid numeric values for rates and hours.");
            txtBasicRate.Clear();
            txtBasicHours.Clear();
            txtBasicTotal.Clear();
            txtHonorRate.Clear();
            txtHonorHours.Clear();
            txtHonorRate.Clear();
            txtOtherRate.Clear();
            txtOtherHours.Clear();
            txtOtherTotal.Clear();
            txtSSS.Clear();
            txtPhilHealth.Clear();
            txtTax.Clear();
            txtGrossIncome.Clear();
            txtNetIncome.Clear();
            txtSSSLoan.Text = "0.00";
            txtPagibigLoan.Text = "0.00";
            txtFacultySavings.Text = "0.00";
            txtFacultyLoan.Text = "0.00";
            txtSalaryLoan.Text = "0.00";
        }

        private void txtPagibigLoan_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtOtherDeduction_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
