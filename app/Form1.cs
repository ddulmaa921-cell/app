
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace app
{
    public partial class Form1 : Form
    {
        string expression = "";
        bool resultShown = false;

        public Form1()
        {
            InitializeComponent();

            // Дэлгэцийн тохиргоо
            button6.Text = "0";
            button6.Font = new Font("Arial", 24, FontStyle.Bold);
            button6.TextAlign = ContentAlignment.MiddleRight;
            button6.Enabled = false;

            // Бүх товчлуурын үйлдлийг холбох
            Button[] buttons =
            {
                button7, button8, button9, button10,
                button14, button15, button16, button17,
                button22, button23, button24, button25,
                button30, button31, button32, button33,
                button38, button40, button1
            };

            foreach (Button btn in buttons)
            {
                btn.Click += CalculatorButton_Click;
            }
        }

        private void CalculatorButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string value = btn.Text;

            // AC - арилгах
            if (value == "AC")
            {
                expression = "";
                button6.Text = "0";
                resultShown = false;
                return;
            }

            // Тэнцүү
            if (value == "=")
            {
                Calculate();
                return;
            }

            // Хувь
            if (value == "%")
            {
                expression += "/100";
                button6.Text = expression;
                resultShown = false;
                return;
            }

            // Хаалт
            if (value == "( )")
            {
                if (expression.Length == 0 ||
                    expression.EndsWith("+") ||
                    expression.EndsWith("-") ||
                    expression.EndsWith("*") ||
                    expression.EndsWith("/") ||
                    expression.EndsWith("("))
                {
                    expression += "(";
                }
                else
                {
                    expression += ")";
                }

                button6.Text = expression;
                resultShown = false;
                return;
            }

            // Үр дүн гарсны дараа шинэ тоо эхлүүлэх
            if (resultShown &&
                "0123456789.".Contains(value))
            {
                expression = "";
                resultShown = false;
            }

            // Цэг
            if (value == ".")
            {
                if (expression.Length == 0 ||
                    "+-*/(".Contains(expression[^1]))
                {
                    expression += "0.";
                }
                else
                {
                    string[] parts = expression.Split(
                        '+', '-', '*', '/', '(', ')');

                    if (!parts[^1].Contains("."))
                        expression += ".";
                }
            }
            else
            {
                expression += value;
            }

            button6.Text = expression;
        }

        private void Calculate()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(expression))
                    return;

                object result = new DataTable().Compute(
                    expression, null);

                if (result == DBNull.Value)
                {
                    button6.Text = "Алдаа";
                    expression = "";
                    return;
                }

                double answer = Convert.ToDouble(result);

                expression = answer.ToString(
                    System.Globalization.CultureInfo.InvariantCulture);

                button6.Text = expression;
                resultShown = true;
            }
            catch
            {
                button6.Text = "Алдаа";
                expression = "";
                resultShown = false;
            }
        }

        private void button1_Click(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
        private void button7_Click(object sender, EventArgs e) { }
        private void button8_Click(object sender, EventArgs e) { }
        private void button6_Click(object sender, EventArgs e) { }
        private void button14_Click(object sender, EventArgs e) { }
        private void button15_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
        private void button38_Click(object sender, EventArgs e) { }
    }
}
