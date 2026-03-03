using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Java_IT202NS_Lesson4Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double sss_contrib, pagibig_contrib, philhealth_contrib, tax_contrib, sss_loan, pagibig_loan, salary_loan, faculty_sav_loan, faculty_sav_dep, other_deduction, total_contrib, total_loan, total_deduction, grossincome, netincome;

            sss_contrib = Convert.ToDouble(textBox22.Text);
            pagibig_contrib = Convert.ToDouble(textBox24.Text);
            philhealth_contrib = Convert.ToDouble(textBox23.Text);
            tax_contrib = Convert.ToDouble(textBox25.Text);
            sss_loan = Convert.ToDouble(textBox26.Text);
            pagibig_loan = Convert.ToDouble(textBox27.Text);
            salary_loan = Convert.ToDouble(textBox30.Text);
            faculty_sav_loan = Convert.ToDouble(textBox29.Text);
            faculty_sav_dep = Convert.ToDouble(textBox28.Text);
            other_deduction = Convert.ToDouble(textBox31.Text);
            grossincome = Convert.ToDouble(textBox19.Text);
            // formula to compute the desired data to be computed
            total_contrib = sss_contrib + pagibig_contrib + philhealth_contrib +
            tax_contrib;
            total_loan = sss_loan + pagibig_loan + salary_loan + faculty_sav_loan +
            faculty_sav_dep + other_deduction;
            total_deduction = total_contrib + total_loan;
            //codes for converting numeric data to string and displayed it inside the textboxes
            textBox21.Text = total_deduction.ToString("n"); 
            netincome = grossincome - total_deduction;
            textBox20.Text = netincome.ToString("n");
        }

        private void textBox22_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox23_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox24_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox27_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox20_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox21_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox19_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox25_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox26_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox28_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox30_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox29_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox31_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
            textBox10.Clear();
            textBox11.Clear();
            textBox12.Clear();
            textBox13.Clear();
            textBox14.Clear();
            textBox15.Clear();
            textBox16.Clear();
            textBox17.Clear();
            textBox18.Clear();
            textBox19.Clear();
            textBox20.Clear();
            textBox21.Clear();
            textBox22.Clear();
            textBox23.Clear();
            textBox24.Clear();
            textBox25.Clear();
            textBox26.Clear();
            textBox27.Clear();
            textBox28.Clear();
            textBox29.Clear();
            textBox30.Clear();
            textBox31.Clear();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
            textBox10.Clear();
            textBox11.Clear();
            textBox12.Clear();
            textBox13.Clear();
            textBox14.Clear();
            textBox15.Clear();
            textBox16.Clear();
            textBox17.Clear();
            textBox18.Clear();
            textBox19.Clear();
            textBox20.Clear();
            textBox21.Clear();
            textBox22.Clear();
            textBox23.Clear();
            textBox24.Clear();
            textBox25.Clear();
            textBox26.Clear();
            textBox27.Clear();
            textBox28.Clear();
            textBox29.Clear();
            textBox30.Clear();
            textBox31.Clear();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {

            Acitivity4 f2 = new Acitivity4();
            
        }

        private void button5_Click(object sender, EventArgs e)
        {
            double Firstname, Lastname, EmployeeNumber, Department, Position, GrossIncome, TotalDeduction, NetIncome;
            listView1.Items.Add("Employee Number: " +""+ textBox1. Text );
            listView1.Items.Add("Firstname: " + "" + textBox2.Text);
            listView1.Items.Add("Middle Name: " + "" + textBox3.Text);
            listView1.Items.Add("Surname: " + "" + textBox4.Text);
            listView1.Items.Add("Civil Status: " + "" + textBox5.Text);
            listView1.Items.Add("Designation: " + "" + textBox6.Text);
            listView1.Items.Add("Number of Dependent(s): " + "" + textBox7.Text);
            listView1.Items.Add("Paydate: " + "" + dateTimePicker1.Text);
            listView1.Items.Add("Employee Status: " + "" + textBox8.Text);
            listView1.Items.Add("Department: " + "" + textBox9.Text);
            listView1.Items.Add("-----------------------------------------------------------------------------------------------------");
            listView1.Items.Add("BP Num. of Hrs.: " + "" + textBox10.Text);
            listView1.Items.Add("BP Rate of Hrs.: " + "" + textBox11.Text);
            listView1.Items.Add("Basic Pay Income " + "" + textBox12.Text);
            listView1.Items.Add("HI Num. of Hrs.: " + "" + textBox13.Text);
            listView1.Items.Add("HI Rate. of Hrs.: " + "" + textBox14.Text);
            listView1.Items.Add("Honorarium Income " + "" + textBox15.Text);
            listView1.Items.Add("OTI NUm. of Hrs.: " + "" + textBox16.Text);
            listView1.Items.Add("OTI Rate of Hrs.: " + "" + textBox17.Text);
            listView1.Items.Add("Other Income " + "" + textBox18.Text);
            listView1.Items.Add("-----------------------------------------------------------------------------------------------------");
            listView1.Items.Add("Gross Income: " + "" + textBox19.Text);
            listView1.Items.Add("Net Income: " + "" + textBox20.Text);
            listView1.Items.Add("Total Deductions: " + "" + textBox21.Text);
            listView1.Items.Add("SSS Contribution: " + "" + textBox22.Text);
            listView1.Items.Add("Philhealth Contribution: " + "" + textBox23.Text);
            listView1.Items.Add("Pagibig Contribution: " + "" + textBox24.Text);
            listView1.Items.Add("Tax Contribution: " + "" + textBox25.Text);
            listView1.Items.Add("SSS Loan: " + "" + textBox26.Text);
            listView1.Items.Add("Pagibig Loan: " + "" + textBox27.Text);
            listView1.Items.Add("Faculty SAvings Deposit"+""+ textBox28.Text);
            listView1.Items.Add("Faculty Savings Loan: " + "" + textBox29.Text);
            listView1.Items.Add("Salary Loan: " + "" + textBox30.Text);
            listView1.Items.Add("Other Deduction: " + "" + textBox31.Text);





        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox13_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox15_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
