using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp10
{
    public partial class MainForm : Form
    {
        private readonly string secretPin = "1111";
        private string currentInput = "";

        private Label[] pinLabels;

        public MainForm()
        {
            InitializeComponent();
            CreatePinPad();
        }

        private void CreatePinPad()
        {
            this.Text = "Ввод PIN-кода";
            this.Size = new Size(450, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            pinLabels = new Label[4];
            int startX = 100;
            int labelWidth = 50;
            for (int i = 0; i < 4; i++)
            {
                pinLabels[i] = new Label()
                {
                    Location = new Point(startX + i * (labelWidth + 10), 40),
                    Size = new Size(labelWidth, 40),
                    BorderStyle = BorderStyle.FixedSingle,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Courier New", 16, FontStyle.Bold),
                    Text = "_"
                };
                this.Controls.Add(pinLabels[i]);
            }

            int buttonWidth = 60;
            int buttonHeight = 50;
            int panelStartX = 70;
            int panelStartY = 120;
            int spacing = 10;

            string[] digits = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "X", "0", "<" };

            for (int i = 0; i < digits.Length; i++)
            {
                int row = i / 4;
                int col = i % 4;
                int x = panelStartX + col * (buttonWidth + spacing);
                int y = panelStartY + row * (buttonHeight + spacing);

                Button btn = new Button()
                {
                    Text = digits[i],
                    Size = new Size(buttonWidth, buttonHeight),
                    Location = new Point(x, y),
                    Font = new Font("Arial", 14, FontStyle.Bold),
                    Tag = digits[i]
                };

                btn.Click += DigitButton_Click;
                this.Controls.Add(btn);
            }

            Button submitButton = new Button()
            {
                Text = "ВВОД",
                Size = new Size(280, 50),
                Location = new Point(panelStartX, panelStartY + 4 * (buttonHeight + spacing)),
                Font = new Font("Arial", 14, FontStyle.Bold),
                BackColor = Color.LightGreen
            };
            submitButton.Click += SubmitButton_Click;
            this.Controls.Add(submitButton);

            UpdatePinDisplay();
        }

        private void DigitButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string value = btn.Tag.ToString();

            if (value == "X")
            {
                currentInput = "";
            }
            else if (value == "<")
            {
                if (currentInput.Length > 0)
                    currentInput = currentInput.Substring(0, currentInput.Length - 1);
            }
            else
            {
                if (currentInput.Length < 4)
                    currentInput += value;
            }

            UpdatePinDisplay();
        }

        private void UpdatePinDisplay()
        {
            for (int i = 0; i < 4; i++)
            {
                if (i < currentInput.Length)
                    pinLabels[i].Text = currentInput[i].ToString();
                else
                    pinLabels[i].Text = "_";

                if (i == currentInput.Length && currentInput.Length < 4)
                    pinLabels[i].BackColor = Color.DarkRed;
                else
                    pinLabels[i].BackColor = SystemColors.Control;
            }
        }

        private void SubmitButton_Click(object sender, EventArgs e)
        {
            if (currentInput == secretPin)
            {
                MessageBox.Show("Доступ разрешён.", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("В доступе отказано.", "Результат", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
