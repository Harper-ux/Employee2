using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Employee
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.groupBoxType = new System.Windows.Forms.GroupBox();
            this.rdoCommission = new System.Windows.Forms.RadioButton();
            this.rdoHourly = new System.Windows.Forms.RadioButton();
            this.rdoSalaried = new System.Windows.Forms.RadioButton();
            this.lblField1 = new System.Windows.Forms.Label();
            this.lblField2 = new System.Windows.Forms.Label();
            this.txtField1 = new System.Windows.Forms.TextBox();
            this.txtField2 = new System.Windows.Forms.TextBox();
            this.btnAddEmployee = new System.Windows.Forms.Button();
            this.lstEmployees = new System.Windows.Forms.ListBox();
            this.lblTotalPayroll = new System.Windows.Forms.Label();
            this.groupBoxType.SuspendLayout();
            this.SuspendLayout();

            // Labels and textboxes for basic info
            this.lblFirstName.Location = new System.Drawing.Point(20, 20);
            this.lblFirstName.Text = "First Name:";
            this.txtFirstName.Location = new System.Drawing.Point(120, 17);

            this.lblLastName.Location = new System.Drawing.Point(20, 55);
            this.lblLastName.Text = "Last Name:";
            this.txtLastName.Location = new System.Drawing.Point(120, 52);

            // GroupBox for employee type
            // Ensure radio buttons are added to the groupBox so CheckedChanged fires as expected
            this.groupBoxType.Controls.Add(this.rdoCommission);
            this.groupBoxType.Controls.Add(this.rdoHourly);
            this.groupBoxType.Controls.Add(this.rdoSalaried);
            this.groupBoxType.Location = new System.Drawing.Point(20, 125);
            this.groupBoxType.Size = new System.Drawing.Size(280, 90);
            this.groupBoxType.Text = "Employee Type";

            // Radio buttons
            this.rdoSalaried.Location = new System.Drawing.Point(10, 25);
            this.rdoSalaried.Text = "Salaried";
            // wire up event handlers so the UI updates when selection changes
            rdoSalaried.CheckedChanged += new System.EventHandler(this.rdoSalaried_CheckedChanged);

            this.rdoHourly.Location = new System.Drawing.Point(100, 25);
            this.rdoHourly.Text = "Hourly";
            this.rdoHourly.CheckedChanged += new System.EventHandler(this.rdoHourly_CheckedChanged);

            this.rdoCommission.Location = new System.Drawing.Point(180, 25);
            this.rdoCommission.Text = "Commission";
            this.rdoCommission.CheckedChanged += new System.EventHandler(this.rdoCommission_CheckedChanged);

            // Dynamic fields
            this.lblField1.Location = new System.Drawing.Point(20, 230);
            this.lblField1.Text = "Weekly Salary:";
            this.txtField1.Location = new System.Drawing.Point(120, 227);

            this.lblField2.Location = new System.Drawing.Point(20, 265);
            this.lblField2.Text = "Field 2:";
            this.lblField2.Visible = false;
            this.txtField2.Location = new System.Drawing.Point(120, 262);
            this.txtField2.Visible = false;

            // Add button
            this.btnAddEmployee.Location = new System.Drawing.Point(20, 305);
            this.btnAddEmployee.Size = new System.Drawing.Size(280, 30);
            this.btnAddEmployee.Text = "Add Employee";
            this.btnAddEmployee.Click += new System.EventHandler(this.btnAddEmployee_Click);

            // List box for output
            this.lstEmployees.Location = new System.Drawing.Point(320, 20);
            this.lstEmployees.Size = new System.Drawing.Size(400, 280);

            // Total Payroll label
            this.lblTotalPayroll.Location = new System.Drawing.Point(320, 310);
            this.lblTotalPayroll.Size = new System.Drawing.Size(400, 25);
            this.lblTotalPayroll.Text = "Total Payroll: $0.00";
            this.lblTotalPayroll.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            // Form layout
            this.ClientSize = new System.Drawing.Size(750, 360);
            this.Controls.Add(this.lblFirstName);
            this.Controls.Add(this.txtFirstName);
            this.Controls.Add(this.lblLastName);
            this.Controls.Add(this.txtLastName);
            this.Controls.Add(this.groupBoxType);
            this.Controls.Add(this.lblField1);
            this.Controls.Add(this.txtField1);
            // Make sure the second dynamic label and textbox are also added to the form
            this.Controls.Add(this.lblField2);
            this.Controls.Add(this.txtField2);
            this.Controls.Add(this.btnAddEmployee);
            this.Controls.Add(this.lstEmployees);
            this.Controls.Add(this.lblTotalPayroll);
            this.Text = "Employee Payroll System";
            this.groupBoxType.ResumeLayout(false);
            this.ResumeLayout(false);
        }
       
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.GroupBox groupBoxType;
        private System.Windows.Forms.RadioButton rdoCommission;
        private System.Windows.Forms.RadioButton rdoHourly;
        private System.Windows.Forms.RadioButton rdoSalaried;
        private System.Windows.Forms.Label lblField1;
        private System.Windows.Forms.Label lblField2;
        private System.Windows.Forms.TextBox txtField1;
        private System.Windows.Forms.TextBox txtField2;
        private System.Windows.Forms.Button btnAddEmployee;
        private System.Windows.Forms.ListBox lstEmployees;
        private System.Windows.Forms.Label lblTotalPayroll;

        private void Form1_Load(object sender, EventArgs e)
        {
            InitializeComponent();

        }
        private readonly List<Employee> employees = new List<Employee>();
        private decimal totalPayroll = 0m;
        private int hourlyRate;
        private int hoursWorked;
        private int grossSales;
        private int commissionRate;

        private void btnAddEmployee_Click(object? sender, EventArgs e)
        {
            




            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string employeeType = rdoSalaried.Checked ? "Salaried" :
                                  rdoHourly.Checked ? "Hourly" :
                                  rdoCommission.Checked ? "Commission" : "Unknown";

            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                MessageBox.Show("Please enter both first and last names.");
                return;
            }

            // Handle Salaried employees using the available SalaryEmployee constructor.
            if (rdoSalaried.Checked)
            {
                if (!double.TryParse(txtField1.Text, out double weeklySalary))
                {
                    MessageBox.Show("Please enter a valid weekly salary.");
                    return;
                }

                // SalaryEmployee has constructor (string, string, double)
                var salaried = new SalaryEmployee(firstName, lastName, weeklySalary);
                employees.Add(salaried); // preserve typed Employee objects when possible
                double earnings = salaried.Earnings();
                totalPayroll += (decimal)earnings;

                lstEmployees.Items.Add($"{salaried} - Earnings: {earnings:C}");
            }
            else if (rdoHourly.Checked)
            {
               
               var hourly = new HourlyEmployee(firstName, lastName, hourlyRate, hoursWorked);
                if (!int.TryParse(txtField1.Text, out hourlyRate) || !int.TryParse(txtField2.Text, out hoursWorked))
                {
                    MessageBox.Show("Please enter valid numbers for hourly rate and hours worked.");
                    return;
                }
                hourly.HoursWorked = hoursWorked;
                employees.Add(hourly); // preserve typed Employee objects when possible
                double earnings = hourly.Earnings();
                totalPayroll += (decimal)earnings;
                lstEmployees.Items.Add($"{hourly} - Earnings: {earnings:C}");
            }
            else if (rdoCommission.Checked)
            {
                // For Commission employees compute earnings from inputs: gross sales and commission rate.
               
                if (!int.TryParse(txtField1.Text, out grossSales) || !int.TryParse(txtField2.Text, out commissionRate))
                {
                    MessageBox.Show("Please enter valid numbers for gross sales and commission rate.");
                    return;
                }
                var commission = new CommisionEmployee(firstName, lastName, grossSales, commissionRate);
                double earnings = commission.Earnings();
                totalPayroll += (decimal)earnings;
                lstEmployees.Items.Add($"{firstName} {lastName} (Commission) - Earnings: {earnings:C}");
            }
            else
            {
                lstEmployees.Items.Add($"{firstName} {lastName} ({employeeType})");
            }

            // Update total payroll label so the field is used and the value is visible.
            lblTotalPayroll.Text = $"Total Payroll: {totalPayroll:C}";

            // Clear common fields (keep dynamic fields as-is to allow quick additional entries)
            txtFirstName.Clear();
            txtLastName.Clear();
        }
        private void rdoSalaried_CheckedChanged(object? sender, EventArgs e)
        {
            // Update dynamic fields for Salaried employee
            lblField1.Text = "Weekly Salary:";
            lblField1.Visible = true;
            txtField1.Visible = true;
            lblField2.Visible = false;
            txtField2.Visible = false;
        }

        private void rdoHourly_CheckedChanged(object? sender, EventArgs e)
        {
            // Update dynamic fields for Hourly employee
            lblField1.Text = "Hourly Rate:";
            lblField1.Visible = true;
            txtField1.Visible = true;
            lblField2.Text = "Hours Worked:";
            lblField2.Visible = true;
            txtField2.Visible = true;
        }

        private void rdoCommission_CheckedChanged(object? sender, EventArgs e)
        {
            // Update dynamic fields for Commission employee
            lblField1.Text = "Gross Sales:";
            lblField1.Visible = true;
            txtField1.Visible = true;
            lblField2.Text = "Commission Rate (%):";
            lblField2.Visible = true;
            txtField2.Visible = true;
        }
    }
}
