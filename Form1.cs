// Name: Luciano Lucatorto
// Date: 5/31/2026

using System;
using System.Windows.Forms;

namespace StadiumSeating
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Sets the default output values to $0.00 for all income text values, and reveue
            lblClassAIncome.Text = "$0.00";
            lblClassBIncome.Text = "$0.00";
            lblClassCIncome.Text = "$0.00";
            lblTotalRevenue.Text = "$0.00";
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Constants for the ticket prices for each class
            const decimal CLASS_A_PRICE = 15m;
            const decimal CLASS_B_PRICE = 12m;
            const decimal CLASS_C_PRICE = 9m;

            // Gets the input values from the textboxes 
            int classASeats = int.Parse(txtClassA.Text);
            int classBSeats = int.Parse(txtClassB.Text);
            int classCSeats = int.Parse(txtClassC.Text);

            // Calculates the income and the total reveneu
            decimal classAIncome = classASeats * CLASS_A_PRICE;
            decimal classBIncome = classBSeats * CLASS_B_PRICE;
            decimal classCIncome = classCSeats * CLASS_C_PRICE;

            decimal totalRevenue = classAIncome + classBIncome + classCIncome;

            // Displays the income results and total revenue
            lblClassAIncome.Text = classAIncome.ToString("C");
            lblClassBIncome.Text = classBIncome.ToString("C");
            lblClassCIncome.Text = classCIncome.ToString("C");
            lblTotalRevenue.Text = totalRevenue.ToString("C");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Clears all text from input boxes
            txtClassA.Clear();
            txtClassB.Clear();
            txtClassC.Clear();

            // Resets all text for output boxes back to $0.00
            lblClassAIncome.Text = "$0.00";
            lblClassBIncome.Text = "$0.00";
            lblClassCIncome.Text = "$0.00";
            lblTotalRevenue.Text = "$0.00";

            // Puts cursor in the first text box
            txtClassA.Focus();
        }

        // Exits the applications
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}