/*
 * Name: Madison Dorse
 * Class: Object Oriented Programming
 * Due Date: October 26th, 2025
 * Description: frmRealID
 */

using System;
using System.Drawing;
using System.Windows.Forms;

namespace Week_7_Project
{
    public partial class frmRealID : Form
    {
        // Constants for operations
        const int ADD = 1;
        const int SUBTRACT = 2;
        const int MULTIPLY = 3;
        const int DIVIDE = 4;
        const int MODULUS = 5;

        public frmRealID()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Valid ID Required";  // Title Bar Text
        }

        // Core calculation method
        private double PerformOperation(double left, double right, int operation)
        {
            double result = 0;

            switch (operation)
            {
                case ADD:
                    result = left + right;
                    break;
                case SUBTRACT:
                    result = left - right;
                    break;
                case MULTIPLY:
                    result = left * right;
                    break;
                case DIVIDE:
                    result = left / right;
                    break;
                case MODULUS:
                    result = left % right;
                    break;
            }

            return result;
        }

        // Unified validation & calculation handler
        private void HandleOperation(int operation)
        {
            lblResult.ForeColor = Color.Black; // Default (valid) color
            lblResult.Text = "";

            double left = 0, right = 0;
            string errorMessages = "";

            try
            {
                // Validate empty fields
                if (string.IsNullOrWhiteSpace(txtLeftOperand.Text))
                    errorMessages += "Left operand cannot be empty.\n";
                if (string.IsNullOrWhiteSpace(txtRightOperand.Text))
                    errorMessages += "Right operand cannot be empty.\n";

                // Stop early if either field empty
                if (!string.IsNullOrEmpty(errorMessages))
                {
                    lblResult.ForeColor = Color.Red;
                    lblResult.Text = errorMessages.Trim();
                    return;
                }

                // Try converting to numbers
                if (!double.TryParse(txtLeftOperand.Text, out left))
                    errorMessages += "Left operand must be a valid number.\n";
                if (!double.TryParse(txtRightOperand.Text, out right))
                    errorMessages += "Right operand must be a valid number.\n";

                // Validation for Modulus operation
                if (operation == MODULUS && (left < 0 || right < 0))
                    errorMessages += "Modulus cannot be performed with negative numbers.\n";

                // Division by zero prevention
                if (operation == DIVIDE && right == 0)
                    errorMessages += "Cannot divide by zero.\n";
                if (operation == MODULUS && right == 0)
                    errorMessages += "Cannot perform modulus with zero.\n";

                // If any validation failed, show them all at once
                if (!string.IsNullOrEmpty(errorMessages))
                {
                    lblResult.ForeColor = Color.Red;
                    lblResult.Text = errorMessages.Trim();
                    return;
                }

                // Perform calculation
                double answer = PerformOperation(left, right, operation);
                lblResult.ForeColor = Color.Black;
                lblResult.Text = $"Result: {answer}";
            }
            catch (Exception ex)
            {
                // Unexpected exception
                lblResult.ForeColor = Color.Red;
                lblResult.Text = "An unexpected error occurred: " + ex.Message;
            }
        }

        // --- Button Event Handlers ---

        private void btnAdd_Click(object sender, EventArgs e)
        {
            HandleOperation(ADD);
        }

        private void btnSubtract_Click(object sender, EventArgs e)
        {
            HandleOperation(SUBTRACT);
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            HandleOperation(MULTIPLY);
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            HandleOperation(DIVIDE);
        }

        private void btnModulus_Click(object sender, EventArgs e)
        {
            HandleOperation(MODULUS);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtLeftOperand.Text = "";
            txtRightOperand.Text = "";
            lblResult.Text = "";
            txtLeftOperand.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
