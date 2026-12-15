using System;
using System.Drawing;
using System.Windows.Forms;
using MatMaApp.Controls;

namespace MatMaApp
{
    public partial class MainForm : Form
    {
        TabControl tabMain;

        public MainForm()
        {
            InitializeComponent();
            KhoiTaoGiaoDien();
        }

        private void KhoiTaoGiaoDien()
        {
            this.Text = "Chương trình minh họa các giải thuật mã hóa - An toàn mạng máy tính";
            this.Font = new Font("Segoe UI", 10F);
            this.StartPosition = FormStartPosition.CenterScreen;

            Rectangle vung = Screen.GetWorkingArea(this);
            this.Width = vung.Width * 7 / 10;
            this.Height = vung.Height * 8 / 10;
            this.MinimumSize = new Size(vung.Width / 2, vung.Height / 2);

            tabMain = new TabControl();
            tabMain.Dock = DockStyle.Fill;

            TabPage tabPlayfair = new TabPage("Mã hóa Playfair");
            PlayfairControl ucPlayfair = new PlayfairControl();
            ucPlayfair.Dock = DockStyle.Fill;
            tabPlayfair.Controls.Add(ucPlayfair);

            TabPage tabRsa = new TabPage("Mã hóa RSA");
            RsaControl ucRsa = new RsaControl();
            ucRsa.Dock = DockStyle.Fill;
            tabRsa.Controls.Add(ucRsa);

            TabPage tabSymmetric = new TabPage("Mã hóa DES / AES");
            SymmetricControl ucSymmetric = new SymmetricControl();
            ucSymmetric.Dock = DockStyle.Fill;
            tabSymmetric.Controls.Add(ucSymmetric);

            tabMain.TabPages.Add(tabPlayfair);
            tabMain.TabPages.Add(tabRsa);
            tabMain.TabPages.Add(tabSymmetric);

            this.Controls.Add(tabMain);
        }
    }
}