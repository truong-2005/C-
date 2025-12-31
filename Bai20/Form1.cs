using System;
using System.Drawing;
using System.Windows.Forms;

namespace Example20
{
    public partial class Form1 : Form
    {
        double value1 = 0;
        string operation = "";
        bool isNewInput = true;

        public Form1()
        {
            InitializeComponent();
        }

        void CreateButtons()
        {
            string[] texts =
            {
                "7","8","9","/",
                "4","5","6","*",
                "1","2","3","-",
                "0",".","=","+",
                "C","CE","±","√",
                "%","1/x"
            };

            int x = 12, y = 80;
            int w = 75, h = 50;
            int i = 0;

            foreach (string t in texts)
            {
                Button btn = new Button();
                btn.Text = t;
                btn.Size = new Size(w, h);
                btn.Location = new Point(x, y);
                btn.Font = new Font("Segoe UI", 12);
                btn.Click += Button_Click;
                Controls.Add(btn);

                x += w + 5;
                i++;
                if (i % 4 == 0)
                {
                    x = 12;
                    y += h + 5;
                }
            }
        }

        private void Button_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string t = btn.Text;

            if (char.IsDigit(t, 0) || t == ".")
            {
                if (isNewInput)
                {
                    txtDisplay.Text = "";
                    isNewInput = false;
                }
                txtDisplay.Text += t;
                return;
            }

            switch (t)
            {
                case "+":
                case "-":
                case "*":
                case "/":
                    value1 = double.Parse(txtDisplay.Text);
                    operation = t;
                    isNewInput = true;
                    break;

                case "=":
                    double value2 = double.Parse(txtDisplay.Text);
                    double result = 0;

                    switch (operation)
                    {
                        case "+": result = value1 + value2; break;
                        case "-": result = value1 - value2; break;
                        case "*": result = value1 * value2; break;
                        case "/":
                            if (value2 == 0)
                            {
                                MessageBox.Show("Không chia được cho 0");
                                return;
                            }
                            result = value1 / value2;
                            break;
                    }

                    txtDisplay.Text = result.ToString();
                    isNewInput = true;
                    break;

                case "C":
                    txtDisplay.Text = "0";
                    value1 = 0;
                    operation = "";
                    break;

                case "CE":
                    txtDisplay.Text = "0";
                    break;

                case "±":
                    txtDisplay.Text = (-double.Parse(txtDisplay.Text)).ToString();
                    break;

                case "√":
                    txtDisplay.Text = Math.Sqrt(double.Parse(txtDisplay.Text)).ToString();
                    break;

                case "1/x":
                    txtDisplay.Text = (1 / double.Parse(txtDisplay.Text)).ToString();
                    break;

                case "%":
                    txtDisplay.Text = (double.Parse(txtDisplay.Text) / 100).ToString();
                    break;
            }
        }
    }
}
