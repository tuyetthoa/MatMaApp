using System;
using System.Drawing;
using System.Globalization;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MatMaApp.Core;

namespace MatMaApp.Controls
{
    public partial class RsaControl : UserControl
    {
        ComboBox cboSoBit = new ComboBox();
        TextBox txtN = new TextBox();
        TextBox txtE = new TextBox();
        TextBox txtD = new TextBox();
        TextBox txtBanRo = new TextBox();
        TextBox txtBanMa = new TextBox();
        Button btnSinhKhoa = new Button();
        Button btnMaHoa = new Button();
        Button btnGiaiMa = new Button();
        Button btnXoa = new Button();
        Label lblTrangThai = new Label();

        public RsaControl()
        {
            InitializeComponent();
            KhoiTaoGiaoDien();
            KhoiTaoKySo();
        }

        private void KhoiTaoGiaoDien()
        {
            this.Dock = DockStyle.Fill;
            this.Font = new Font("Segoe UI", 10F);
            Font mono = new Font("Consolas", 10F);

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 5;
            root.Padding = new Padding(12);
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // ----- Khung 1: khóa RSA -----
            cboSoBit.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSoBit.Width = 110;
            cboSoBit.Margin = new Padding(3, 7, 10, 3);
            cboSoBit.Items.AddRange(new object[] { 128, 256, 512, 1024, 2048 });

            CauHinhNut(btnSinhKhoa, "Sinh khóa RSA ngẫu nhiên");
            CauHinhNut(btnMaHoa, "Mã hóa");
            CauHinhNut(btnGiaiMa, "Giải mã");
            CauHinhNut(btnXoa, "Xóa nội dung");

            CauHinhOKhoaLon(txtN, mono);
            CauHinhOKhoaLon(txtD, mono);
            txtE.Font = mono;
            txtE.Dock = DockStyle.Fill;

            FlowLayoutPanel hangSinhKhoa = new FlowLayoutPanel();
            hangSinhKhoa.Dock = DockStyle.Fill;
            hangSinhKhoa.AutoSize = true;
            hangSinhKhoa.WrapContents = false;
            hangSinhKhoa.Controls.Add(cboSoBit);
            hangSinhKhoa.Controls.Add(btnSinhKhoa);

            Label nhanN = TaoNhan("Modulus n:");
            nhanN.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            Label nhanD = TaoNhan("Số mũ bí mật d:");
            nhanD.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            TableLayoutPanel cfg = new TableLayoutPanel();
            cfg.Dock = DockStyle.Fill;
            cfg.AutoSize = true;
            cfg.ColumnCount = 2;
            cfg.RowCount = 4;
            cfg.Padding = new Padding(6, 4, 6, 6);
            cfg.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            cfg.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 4; i++)
                cfg.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            cfg.Controls.Add(TaoNhan("Độ dài khóa (bit):"), 0, 0);
            cfg.Controls.Add(hangSinhKhoa, 1, 0);
            cfg.Controls.Add(nhanN, 0, 1);
            cfg.Controls.Add(txtN, 1, 1);
            cfg.Controls.Add(TaoNhan("Số mũ công khai e:"), 0, 2);
            cfg.Controls.Add(txtE, 1, 2);
            cfg.Controls.Add(nhanD, 0, 3);
            cfg.Controls.Add(txtD, 1, 3);

            GroupBox gbKhoa = new GroupBox();
            gbKhoa.Text = "1. Khóa RSA (khóa công khai: e, n; khóa riêng: d, n)";
            gbKhoa.Dock = DockStyle.Fill;
            gbKhoa.AutoSize = true;
            gbKhoa.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            gbKhoa.Padding = new Padding(8, 4, 8, 8);
            gbKhoa.Controls.Add(cfg);

            // ----- Khung 2: bản rõ -----
            txtBanRo.Multiline = true;
            txtBanRo.ScrollBars = ScrollBars.Vertical;
            txtBanRo.AcceptsReturn = true;
            txtBanRo.Dock = DockStyle.Fill;

            GroupBox gbBanRo = new GroupBox();
            gbBanRo.Text = "2. Bản rõ (văn bản gốc, UTF-8)";
            gbBanRo.Dock = DockStyle.Fill;
            gbBanRo.Padding = new Padding(8);
            gbBanRo.Controls.Add(txtBanRo);

            // ----- Hàng nút -----
            FlowLayoutPanel hangNut = new FlowLayoutPanel();
            hangNut.Dock = DockStyle.Fill;
            hangNut.AutoSize = true;
            hangNut.Padding = new Padding(0, 6, 0, 6);
            hangNut.Controls.Add(btnMaHoa);
            hangNut.Controls.Add(btnGiaiMa);
            hangNut.Controls.Add(btnXoa);

            // ----- Khung 3: bản mã -----
            txtBanMa.Multiline = true;
            txtBanMa.ScrollBars = ScrollBars.Vertical;
            txtBanMa.Font = mono;
            txtBanMa.Dock = DockStyle.Fill;

            GroupBox gbBanMa = new GroupBox();
            gbBanMa.Text = "3. Bản mã (các khối số nguyên cách nhau bởi dấu cách)";
            gbBanMa.Dock = DockStyle.Fill;
            gbBanMa.Padding = new Padding(8);
            gbBanMa.Controls.Add(txtBanMa);

            // ----- Dòng trạng thái -----
            lblTrangThai.AutoSize = true;
            lblTrangThai.Dock = DockStyle.Fill;
            lblTrangThai.ForeColor = SystemColors.GrayText;
            lblTrangThai.Padding = new Padding(2, 6, 2, 0);
            lblTrangThai.Text = "Sẵn sàng.";

            root.Controls.Add(gbKhoa, 0, 0);
            root.Controls.Add(gbBanRo, 0, 1);
            root.Controls.Add(hangNut, 0, 2);
            root.Controls.Add(gbBanMa, 0, 3);
            root.Controls.Add(lblTrangThai, 0, 4);
            this.Controls.Add(root);

            btnSinhKhoa.Click += btnSinhKhoa_Click;
            btnMaHoa.Click += btnMaHoa_Click;
            btnGiaiMa.Click += btnGiaiMa_Click;
            btnXoa.Click += btnXoa_Click;

            cboSoBit.SelectedIndex = 2; // 512 bit
        }

        TextBox txtChuKy = new TextBox();

        private void KhoiTaoKySo()
        {
            FlowLayoutPanel hangNut = (FlowLayoutPanel)btnXoa.Parent!;
            TableLayoutPanel root = (TableLayoutPanel)hangNut.Parent!;

            ThemNut(hangNut, "Ký", Ky);
            ThemNut(hangNut, "Xác minh", XacMinh);
            ThemNut(hangNut, "Lưu khóa", LuuKhoa);
            ThemNut(hangNut, "Nạp khóa", NapKhoa);

            txtChuKy.Multiline = true;
            txtChuKy.ScrollBars = ScrollBars.Vertical;
            txtChuKy.Font = new Font("Consolas", 10F);
            txtChuKy.Dock = DockStyle.Fill;

            GroupBox gb = new GroupBox { Text = "4. Chữ ký số (Base64)", Dock = DockStyle.Top, Height = 90, Padding = new Padding(8) };
            gb.Controls.Add(txtChuKy);

            root.RowCount = 6;
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.SetRow(lblTrangThai, 5);
            root.Controls.Add(gb, 0, 4);
        }

        private void ThemNut(FlowLayoutPanel hang, string ten, Action viec)
        {
            Button bt = new Button();
            CauHinhNut(bt, ten);
            bt.Click += (s, ev) =>
            {
                try { viec(); }
                catch (Exception ex)
                {
                    HienTrangThai("Lỗi: " + ex.Message, true);
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            hang.Controls.Add(bt);
        }

        private void Ky()
        {
            if (txtBanRo.Text.Length == 0) throw new ArgumentException("Chưa nhập bản rõ.");
            txtChuKy.Text = RsaSigner.Ky(txtBanRo.Text, DocSo(txtD, "số mũ bí mật d"), DocSo(txtN, "modulus n"));
            HienTrangThai("Đã ký văn bản.", false);
        }

        private void XacMinh()
        {
            if (txtChuKy.Text.Length == 0) throw new ArgumentException("Chưa có chữ ký.");
            bool dung = RsaSigner.XacMinh(txtBanRo.Text, txtChuKy.Text, DocSo(txtE, "số mũ công khai e"), DocSo(txtN, "modulus n"));
            HienTrangThai(dung ? "Chữ ký HỢP LỆ." : "Chữ ký KHÔNG HỢP LỆ.", !dung);
            MessageBox.Show(dung ? "Chữ ký hợp lệ." : "Chữ ký không hợp lệ.", "Xác minh");
        }

        private void LuuKhoa()
        {
            BigInteger n = DocSo(txtN, "modulus n");
            BigInteger e = DocSo(txtE, "số mũ công khai e");
            BigInteger d = txtD.Text.Trim().Length == 0 ? 0 : DocSo(txtD, "số mũ bí mật d");

            using var dlg = new SaveFileDialog { Filter = "File khóa (*.txt)|*.txt", FileName = "rsa_key.txt" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            RsaSigner.LuuKhoa(dlg.FileName, n, e, d);
            HienTrangThai("Đã lưu khóa.", false);
        }

        private void NapKhoa()
        {
            using var dlg = new OpenFileDialog { Filter = "File khóa (*.txt)|*.txt" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            var khoa = RsaSigner.NapKhoa(dlg.FileName);
            txtN.Text = khoa.n.ToString();
            txtE.Text = khoa.e.ToString();
            txtD.Text = khoa.d == 0 ? "" : khoa.d.ToString();
            HienTrangThai("Đã nạp khóa.", false);
        }

        private Label TaoNhan(string text)
        {
            Label lb = new Label();
            lb.Text = text;
            lb.AutoSize = true;
            lb.Anchor = AnchorStyles.Left;
            lb.Margin = new Padding(3, 6, 3, 6);
            return lb;
        }

        private void CauHinhNut(Button bt, string text)
        {
            bt.Text = text;
            bt.AutoSize = true;
            bt.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            bt.Padding = new Padding(14, 4, 14, 4);
            bt.Margin = new Padding(3, 3, 10, 3);
            bt.UseVisualStyleBackColor = true;
        }

        // Ô hiển thị số rất dài (n, d): nhiều dòng, tự xuống dòng, cao khoảng 3 dòng
        private void CauHinhOKhoaLon(TextBox txt, Font mono)
        {
            txt.Font = mono;
            txt.Multiline = true;
            txt.ScrollBars = ScrollBars.Vertical;
            txt.Dock = DockStyle.Fill;
            txt.MinimumSize = new Size(0, mono.Height * 3 + 8);
        }

        private void HienTrangThai(string msg, bool loi)
        {
            if (loi)
                lblTrangThai.ForeColor = Color.Firebrick;
            else
                lblTrangThai.ForeColor = SystemColors.GrayText;
            lblTrangThai.Text = msg;
        }

        // Đọc một số nguyên lớn (hệ thập phân) từ ô nhập
        private BigInteger DocSo(TextBox txt, string ten)
        {
            string s = txt.Text.Replace("\r", "").Replace("\n", "").Replace(" ", "").Trim();
            if (s.Length == 0)
                throw new ArgumentException("Chưa có " + ten + ". Hãy sinh khóa hoặc nhập giá trị.");

            if (!BigInteger.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out BigInteger so) || so < 2)
                throw new ArgumentException(ten + " phải là số nguyên lớn hơn 1 (hệ thập phân).");

            return so;
        }

        private async void btnSinhKhoa_Click(object? sender, EventArgs e)
        {
            int soBit = int.Parse(cboSoBit.Text);

            btnSinhKhoa.Enabled = false;
            cboSoBit.Enabled = false;
            this.UseWaitCursor = true;
            HienTrangThai("Đang sinh khóa " + soBit + " bit, vui lòng đợi...", false);

            try
            {
                // Chạy nền để giao diện không bị đứng khi sinh khóa lớn
                var khoa = await Task.Run(() => RsaCore.SinhKhoa(soBit));

                txtN.Text = khoa.n.ToString();
                txtE.Text = khoa.e.ToString();
                txtD.Text = khoa.d.ToString();
                HienTrangThai("Đã sinh khóa RSA " + soBit + " bit.", false);
            }
            catch (Exception ex)
            {
                HienTrangThai("Lỗi: " + ex.Message, true);
                MessageBox.Show(ex.Message, "Lỗi sinh khóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                this.UseWaitCursor = false;
                btnSinhKhoa.Enabled = true;
                cboSoBit.Enabled = true;
            }
        }

        private void btnMaHoa_Click(object? sender, EventArgs e)
        {
            try
            {
                if (txtBanRo.Text.Length == 0)
                    throw new ArgumentException("Chưa nhập bản rõ.");

                BigInteger soE = DocSo(txtE, "số mũ công khai e");
                BigInteger soN = DocSo(txtN, "modulus n");

                string banMa = RsaCrypto.MaHoa(txtBanRo.Text, soE, soN);
                txtBanMa.Text = banMa;

                int doDaiBanRo = Encoding.UTF8.GetByteCount(txtBanRo.Text);
                int soKhoi = banMa.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
                int kichThuocKhoi = soN.GetByteCount(isUnsigned: true) - 2;
                HienTrangThai("Mã hóa RSA: " + doDaiBanRo + " byte bản rõ → " + soKhoi + " khối (mỗi khối tối đa " + kichThuocKhoi + " byte).", false);
            }
            catch (Exception ex)
            {
                HienTrangThai("Lỗi: " + ex.Message, true);
                MessageBox.Show(ex.Message, "Lỗi mã hóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGiaiMa_Click(object? sender, EventArgs e)
        {
            try
            {
                string banMa = txtBanMa.Text.Replace("\r", " ").Replace("\n", " ").Trim();
                if (banMa.Length == 0)
                    throw new ArgumentException("Chưa có bản mã.");

                BigInteger soD = DocSo(txtD, "số mũ bí mật d");
                BigInteger soN = DocSo(txtN, "modulus n");

                string banRo = RsaCrypto.GiaiMa(banMa, soD, soN);
                txtBanRo.Text = banRo;

                if (banRo.Contains('\uFFFD'))
                    HienTrangThai("Giải mã xong nhưng kết quả có ký tự lỗi: hãy kiểm tra lại khóa d, n có khớp với khóa đã mã hóa không.", true);
                else
                    HienTrangThai("Giải mã RSA thành công.", false);
            }
            catch (FormatException)
            {
                string msg = "Bản mã phải gồm các số nguyên cách nhau bởi dấu cách.";
                HienTrangThai("Lỗi: " + msg, true);
                MessageBox.Show(msg, "Lỗi giải mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                HienTrangThai("Lỗi: " + ex.Message, true);
                MessageBox.Show(ex.Message, "Lỗi giải mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            txtBanRo.Clear();
            txtBanMa.Clear();
            HienTrangThai("Đã xóa nội dung.", false);
        }
    }
}