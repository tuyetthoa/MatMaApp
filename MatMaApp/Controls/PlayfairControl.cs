using System;
using System.Drawing;
using System.Windows.Forms;
using MatMaApp.Core;

namespace MatMaApp.Controls
{
    public partial class PlayfairControl : UserControl
    {
        private readonly TextBox txtKey = new() { Dock = DockStyle.Fill };
        private readonly TextBox txtInput = new() { Dock = DockStyle.Fill, Multiline = true, Height = 80 };
        private readonly TextBox txtOutput = new() { Dock = DockStyle.Fill, Multiline = true, Height = 80, ReadOnly = true };
        private readonly Label lblMatrix = new() { AutoSize = true, Font = new Font("Consolas", 14) };

        public PlayfairControl()
        {
            InitializeComponent();

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(10), AutoScroll = true };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            var btnEncrypt = new Button { Text = "Mã hóa", AutoSize = true };
            var btnDecrypt = new Button { Text = "Giải mã", AutoSize = true };
            btnEncrypt.Click += (s, e) => Run(true);
            btnDecrypt.Click += (s, e) => Run(false);
            var buttons = new FlowLayoutPanel { AutoSize = true };
            buttons.Controls.AddRange(new Control[] { btnEncrypt, btnDecrypt });

            AddRow(layout, "Khóa:", txtKey);
            AddRow(layout, "Đầu vào:", txtInput);
            AddRow(layout, "", buttons);
            AddRow(layout, "Kết quả:", txtOutput);
            AddRow(layout, "Ma trận 5x5:", lblMatrix);
            Controls.Add(layout);
        }

        private static void AddRow(TableLayoutPanel t, string text, Control c)
        {
            int row = t.RowCount++;
            t.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            t.Controls.Add(new Label { Text = text, AutoSize = true }, 0, row);
            t.Controls.Add(c, 1, row);
        }

        private void Run(bool encrypt)
        {
            try
            {
                var m = Playfair.BuildMatrix(txtKey.Text);
                string view = "";
                for (int r = 0; r < 5; r++)
                {
                    for (int c = 0; c < 5; c++) view += m[r, c] + " ";
                    view += Environment.NewLine;
                }
                lblMatrix.Text = view;

                txtOutput.Text = encrypt
                    ? Playfair.Encrypt(txtInput.Text, txtKey.Text)
                    : Playfair.Decrypt(txtInput.Text, txtKey.Text);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Lỗi");
            }
        }
    }
}