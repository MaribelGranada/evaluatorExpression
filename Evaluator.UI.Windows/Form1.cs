using System;
using System.Windows.Forms;
using Evaluator.Core;

namespace Evaluator.UI.Windows
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            try
            {
                string input = display.Text;
                double result = ExpressionEvaluator.Evaluate(input);
                display.Text += "=" + result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Evaluation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

