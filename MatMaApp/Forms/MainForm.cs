using System;
using System.Drawing;
using System.Windows.Forms;
using MatMaApp.Controls;

namespace MatMaApp
{
    public partial class MainForm : Form
    {
        Color mauDam = Color.FromArgb(78, 54, 38);
        Color mauThanh = Color.FromArgb(107, 76, 54);
        Color mauChon = Color.FromArgb(226, 190, 138);
        Color mauNen = Color.FromArgb(250, 244, 232);

        Panel pnlNoiDung;
        Button[] dsNut = new Button[3];
        Control[] dsTrang = new Control[3];

        public MainForm()
        {
            InitializeComponent();
            KhoiTaoGiaoDien();
        }

        private void KhoiTaoGiaoDien()
        {
            this.Text = "Ứng dụng cho các giải thuật mã hóa";
            this.Font = new Font("Segoe UI", 10F);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = mauNen;

            Rectangle vung = Screen.GetWorkingArea(this);
            this.Width = vung.Width * 7 / 10;
            this.Height = vung.Height * 8 / 10;
            this.MinimumSize = new Size(vung.Width / 2, vung.Height / 2);

            int don = this.Font.Height;

            pnlNoiDung = new Panel();
            pnlNoiDung.Dock = DockStyle.Fill;

            FlowLayoutPanel pnlMenu = new FlowLayoutPanel();
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Width = don * 14;
            pnlMenu.BackColor = mauThanh;
            pnlMenu.FlowDirection = FlowDirection.TopDown;
            pnlMenu.WrapContents = false;
            pnlMenu.Padding = new Padding(0, don, 0, 0);

            Panel pnlTieuDe = new Panel();
            pnlTieuDe.Dock = DockStyle.Top;
            pnlTieuDe.Height = don * 4;
            pnlTieuDe.BackColor = mauDam;

            Label lblTieuDe = new Label();
            lblTieuDe.AutoSize = true;
            lblTieuDe.Text = "Ứng dụng cho các giải thuật mã hóa";
            lblTieuDe.Font = new Font("Segoe UI Semibold", 14F);
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.Location = new Point(don, don / 2);

            Label lblPhu = new Label();
            lblPhu.AutoSize = true;
            lblPhu.Text = "Mã hóa và giải mã văn bản";
            lblPhu.ForeColor = Color.FromArgb(222, 200, 170);
            lblPhu.Location = new Point(don, (int)(don * 2.4));

            pnlTieuDe.Controls.Add(lblTieuDe);
            pnlTieuDe.Controls.Add(lblPhu);

            string[] ten = { "Playfair", "RSA", "DES / AES" };
            for (int i = 0; i < 3; i++)
            {
                Button bt = new Button();
                bt.Text = "   " + ten[i];
                bt.Tag = i;
                bt.TextAlign = ContentAlignment.MiddleLeft;
                bt.FlatStyle = FlatStyle.Flat;
                bt.FlatAppearance.BorderSize = 0;
                bt.FlatAppearance.MouseOverBackColor = Color.FromArgb(132, 98, 72);
                bt.Width = don * 14;
                bt.Height = don * 3;
                bt.Margin = new Padding(0);
                bt.Click += btnMenu_Click;
                dsNut[i] = bt;
                pnlMenu.Controls.Add(bt);
            }

            dsTrang[0] = new PlayfairControl();
            dsTrang[1] = new RsaControl();
            dsTrang[2] = new SymmetricControl();
            for (int i = 0; i < 3; i++)
            {
                dsTrang[i].Dock = DockStyle.Fill;
                dsTrang[i].BackColor = mauNen;
                dsTrang[i].Visible = false;
                pnlNoiDung.Controls.Add(dsTrang[i]);
            }

            this.Controls.Add(pnlNoiDung);
            this.Controls.Add(pnlMenu);
            this.Controls.Add(pnlTieuDe);

            ChonTrang(0);
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            Button bt = (Button)sender;
            ChonTrang((int)bt.Tag);
        }

        private void ChonTrang(int vitri)
        {
            for (int i = 0; i < 3; i++)
            {
                if (i == vitri)
                {
                    dsTrang[i].Visible = true;
                    dsNut[i].BackColor = mauChon;
                    dsNut[i].ForeColor = Color.FromArgb(50, 35, 25);
                }
                else
                {
                    dsTrang[i].Visible = false;
                    dsNut[i].BackColor = mauThanh;
                    dsNut[i].ForeColor = Color.White;
                }
            }
        }
    }
}