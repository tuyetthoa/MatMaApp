using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MatMaApp.Core;

namespace MatMaApp.Controls
{
    public partial class SymmetricControl : UserControl
    {
        ComboBox cboAlgo, cboMode, cboKeySize, cboFormat;
        TextBox txtKey, txtIv, txtPlain, txtCipher, txtBlocks, txtLog;
        Button btnGen, btnEnc, btnDec, btnClear, btnDemo;
        Label lblStatus;
        string oldFormat = "Base64";

        public SymmetricControl()
        {
            InitializeComponent();
            KhoiTaoGiaoDien();
        }

        private void KhoiTaoGiaoDien()
        {
            this.Dock = DockStyle.Fill;
            this.Font = new Font("Segoe UI", 10F);
            Font mono = new Font("Consolas", 10F);

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 2;
            root.RowCount = 1;
            root.Padding = new Padding(12);
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));

            TableLayoutPanel trai = new TableLayoutPanel();
            trai.Dock = DockStyle.Fill;
            trai.ColumnCount = 1;
            trai.RowCount = 5;
            trai.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            trai.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            trai.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            trai.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            trai.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            trai.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            TableLayoutPanel phai = new TableLayoutPanel();
            phai.Dock = DockStyle.Fill;
            phai.ColumnCount = 1;
            phai.RowCount = 2;
            phai.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            phai.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
            phai.RowStyles.Add(new RowStyle(SizeType.Percent, 40));

            cboAlgo = TaoCombo("AES", "DES");
            cboMode = TaoCombo("CBC", "ECB");
            cboKeySize = TaoCombo();
            cboFormat = TaoCombo("Base64", "Hex");

            txtKey = new TextBox();
            txtKey.Font = mono;
            txtKey.Dock = DockStyle.Fill;
            txtIv = new TextBox();
            txtIv.Font = mono;
            txtIv.Dock = DockStyle.Fill;

            btnGen = TaoNut("Sinh khóa và IV ngẫu nhiên");
            btnEnc = TaoNut("Mã hóa");
            btnDec = TaoNut("Giải mã");
            btnClear = TaoNut("Xóa nội dung");
            btnDemo = TaoNut("So sánh ECB / CBC");

            TableLayoutPanel cfg = new TableLayoutPanel();
            cfg.Dock = DockStyle.Fill;
            cfg.AutoSize = true;
            cfg.ColumnCount = 4;
            cfg.RowCount = 5;
            cfg.Padding = new Padding(6, 4, 6, 6);
            cfg.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            cfg.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            cfg.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            cfg.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            for (int i = 0; i < 5; i++)
                cfg.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            cfg.Controls.Add(TaoNhan("Thuật toán:"), 0, 0);
            cfg.Controls.Add(cboAlgo, 1, 0);
            cfg.Controls.Add(TaoNhan("Chế độ:"), 2, 0);
            cfg.Controls.Add(cboMode, 3, 0);
            cfg.Controls.Add(TaoNhan("Độ dài khóa (bit):"), 0, 1);
            cfg.Controls.Add(cboKeySize, 1, 1);
            cfg.Controls.Add(TaoNhan("Hiển thị bản mã:"), 2, 1);
            cfg.Controls.Add(cboFormat, 3, 1);
            cfg.Controls.Add(TaoNhan("Khóa K (Hex):"), 0, 2);
            cfg.Controls.Add(txtKey, 1, 2);
            cfg.SetColumnSpan(txtKey, 3);
            cfg.Controls.Add(TaoNhan("Vector IV (Hex):"), 0, 3);
            cfg.Controls.Add(txtIv, 1, 3);
            cfg.SetColumnSpan(txtIv, 3);
            cfg.Controls.Add(btnGen, 1, 4);
            cfg.SetColumnSpan(btnGen, 3);

            GroupBox gbCfg = TaoNhom("Tham số");
            gbCfg.AutoSize = true;
            gbCfg.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            gbCfg.Controls.Add(cfg);

            txtPlain = new TextBox();
            txtPlain.Multiline = true;
            txtPlain.ScrollBars = ScrollBars.Vertical;
            txtPlain.AcceptsReturn = true;
            txtPlain.Dock = DockStyle.Fill;
            GroupBox gbPlain = TaoNhom("Bản rõ (UTF-8)");
            gbPlain.Controls.Add(txtPlain);

            FlowLayoutPanel bar = new FlowLayoutPanel();
            bar.Dock = DockStyle.Fill;
            bar.AutoSize = true;
            bar.Padding = new Padding(0, 6, 0, 6);
            bar.Controls.Add(btnEnc);
            bar.Controls.Add(btnDec);
            bar.Controls.Add(btnClear);
            bar.Controls.Add(btnDemo);

            txtCipher = new TextBox();
            txtCipher.Multiline = true;
            txtCipher.ScrollBars = ScrollBars.Vertical;
            txtCipher.Font = mono;
            txtCipher.Dock = DockStyle.Fill;
            GroupBox gbCipher = TaoNhom("Bản mã");
            gbCipher.Controls.Add(txtCipher);

            lblStatus = new Label();
            lblStatus.AutoSize = true;
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.ForeColor = SystemColors.GrayText;
            lblStatus.Padding = new Padding(2, 6, 2, 0);
            lblStatus.Text = "Sẵn sàng.";

            trai.Controls.Add(gbCfg, 0, 0);
            trai.Controls.Add(gbPlain, 0, 1);
            trai.Controls.Add(bar, 0, 2);
            trai.Controls.Add(gbCipher, 0, 3);
            trai.Controls.Add(lblStatus, 0, 4);

            txtBlocks = new TextBox();
            txtBlocks.Multiline = true;
            txtBlocks.ReadOnly = true;
            txtBlocks.ScrollBars = ScrollBars.Both;
            txtBlocks.WordWrap = false;
            txtBlocks.BackColor = Color.White;
            txtBlocks.Font = mono;
            txtBlocks.Dock = DockStyle.Fill;
            GroupBox gbBlocks = TaoNhom("Bản mã chia theo khối");
            gbBlocks.Controls.Add(txtBlocks);

            txtLog = new TextBox();
            txtLog.Multiline = true;
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.BackColor = Color.White;
            txtLog.Dock = DockStyle.Fill;
            GroupBox gbLog = TaoNhom("Nhật ký thao tác");
            gbLog.Controls.Add(txtLog);

            phai.Controls.Add(gbBlocks, 0, 0);
            phai.Controls.Add(gbLog, 0, 1);

            root.Controls.Add(trai, 0, 0);
            root.Controls.Add(phai, 1, 0);
            this.Controls.Add(root);

            cboAlgo.SelectedIndexChanged += cboAlgo_SelectedIndexChanged;
            cboMode.SelectedIndexChanged += cboMode_SelectedIndexChanged;
            cboFormat.SelectedIndexChanged += cboFormat_SelectedIndexChanged;
            btnGen.Click += btnGen_Click;
            btnEnc.Click += btnEnc_Click;
            btnDec.Click += btnDec_Click;
            btnClear.Click += btnClear_Click;
            btnDemo.Click += btnDemo_Click;

            cboAlgo.SelectedIndex = 0;
            cboMode.SelectedIndex = 0;
            cboFormat.SelectedIndex = 0;
            CapNhatDoDaiKhoa();
            CapNhatIv();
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

        private ComboBox TaoCombo(params object[] items)
        {
            ComboBox cb = new ComboBox();
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
            cb.Dock = DockStyle.Fill;
            cb.Items.AddRange(items);
            return cb;
        }

        private Button TaoNut(string text)
        {
            Button bt = new Button();
            bt.Text = text;
            bt.AutoSize = true;
            bt.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            bt.Padding = new Padding(12, 4, 12, 4);
            bt.Margin = new Padding(3, 3, 8, 3);
            bt.UseVisualStyleBackColor = true;
            return bt;
        }

        private GroupBox TaoNhom(string tieuDe)
        {
            GroupBox gb = new GroupBox();
            gb.Text = tieuDe;
            gb.Dock = DockStyle.Fill;
            gb.Padding = new Padding(8);
            return gb;
        }

        private void HienTrangThai(string msg, bool loi)
        {
            if (loi)
                lblStatus.ForeColor = Color.Firebrick;
            else
                lblStatus.ForeColor = SystemColors.GrayText;
            lblStatus.Text = msg;
            txtLog.AppendText(DateTime.Now.ToString("HH:mm:ss") + "  " + msg + Environment.NewLine);
        }

        private void CapNhatDoDaiKhoa()
        {
            cboKeySize.Items.Clear();
            foreach (int bits in SymmetricCrypto.KeySizesBits(cboAlgo.Text))
                cboKeySize.Items.Add(bits);
            cboKeySize.SelectedIndex = 0;
            cboKeySize.Enabled = cboKeySize.Items.Count > 1;
            txtKey.Clear();
            txtIv.Clear();
        }

        private void CapNhatIv()
        {
            if (cboMode.Text == "CBC")
            {
                txtIv.Enabled = true;
            }
            else
            {
                txtIv.Enabled = false;
                txtIv.Clear();
            }
        }

        private byte[] LayIv()
        {
            if (cboMode.Text == "CBC")
                return SymmetricCrypto.HexToBytes(txtIv.Text);
            return null;
        }

        private string HienThiBanMa(string base64)
        {
            if (cboFormat.Text == "Hex")
                return SymmetricCrypto.ToHex(Convert.FromBase64String(base64));
            return base64;
        }

        private string LayBase64(string text)
        {
            if (cboFormat.Text == "Hex")
                return Convert.ToBase64String(SymmetricCrypto.HexToBytes(text));
            return text;
        }

        private string DinhDangKhoi(byte[] data, int kichThuoc)
        {
            StringBuilder sb = new StringBuilder();
            int soKhoi = (data.Length + kichThuoc - 1) / kichThuoc;
            for (int i = 0; i < soKhoi; i++)
            {
                sb.Append("Khối " + (i + 1) + ": ");
                for (int j = 0; j < kichThuoc; j++)
                {
                    int vitri = i * kichThuoc + j;
                    if (vitri < data.Length)
                        sb.Append(data[vitri].ToString("X2") + " ");
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }

        private bool HaiKhoiDauGiong(byte[] data, int kichThuoc)
        {
            if (data.Length < kichThuoc * 2)
                return false;
            for (int j = 0; j < kichThuoc; j++)
            {
                if (data[j] != data[kichThuoc + j])
                    return false;
            }
            return true;
        }

        private void cboAlgo_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatDoDaiKhoa();
        }

        private void cboMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatIv();
        }

        private void cboFormat_SelectedIndexChanged(object sender, EventArgs e)
        {
            string newFormat = cboFormat.Text;
            if (newFormat == oldFormat)
                return;

            if (txtCipher.Text.Trim() != "")
            {
                try
                {
                    string b64;
                    if (oldFormat == "Hex")
                        b64 = Convert.ToBase64String(SymmetricCrypto.HexToBytes(txtCipher.Text));
                    else
                        b64 = txtCipher.Text.Trim();

                    if (newFormat == "Hex")
                        txtCipher.Text = SymmetricCrypto.ToHex(Convert.FromBase64String(b64));
                    else
                        txtCipher.Text = b64;
                }
                catch
                {
                }
            }
            oldFormat = newFormat;
        }

        private void btnGen_Click(object sender, EventArgs e)
        {
            int bits = (int)cboKeySize.SelectedItem;
            txtKey.Text = SymmetricCrypto.ToHex(SymmetricCrypto.GenerateKey(bits));

            if (cboMode.Text == "CBC")
            {
                txtIv.Text = SymmetricCrypto.ToHex(SymmetricCrypto.GenerateIv(cboAlgo.Text));
                HienTrangThai("Đã sinh khóa " + bits + " bit và IV ngẫu nhiên.", false);
            }
            else
            {
                HienTrangThai("Đã sinh khóa " + bits + " bit.", false);
            }
        }

        private void btnEnc_Click(object sender, EventArgs e)
        {
            try
            {
                byte[] key = SymmetricCrypto.HexToBytes(txtKey.Text);
                string b64 = SymmetricCrypto.EncryptToBase64(txtPlain.Text, cboAlgo.Text, cboMode.Text, key, LayIv());
                txtCipher.Text = HienThiBanMa(b64);

                byte[] cipher = Convert.FromBase64String(b64);
                int kichThuoc = SymmetricCrypto.BlockBytes(cboAlgo.Text);
                int lenPlain = Encoding.UTF8.GetByteCount(txtPlain.Text);

                txtBlocks.Text = cboAlgo.Text + "-" + cboMode.Text + ": " + (cipher.Length / kichThuoc) + " khối, mỗi khối " + kichThuoc + " byte" + Environment.NewLine + Environment.NewLine + DinhDangKhoi(cipher, kichThuoc);
                HienTrangThai("Mã hóa " + cboAlgo.Text + "-" + cboMode.Text + ": " + lenPlain + " byte bản rõ → " + cipher.Length + " byte bản mã (đệm PKCS#7).", false);
            }
            catch (Exception ex)
            {
                HienTrangThai("Lỗi: " + ex.Message, true);
                MessageBox.Show(ex.Message, "Lỗi mã hóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDec_Click(object sender, EventArgs e)
        {
            try
            {
                byte[] key = SymmetricCrypto.HexToBytes(txtKey.Text);
                string b64 = LayBase64(txtCipher.Text);
                txtPlain.Text = SymmetricCrypto.DecryptFromBase64(b64, cboAlgo.Text, cboMode.Text, key, LayIv());

                byte[] cipher = Convert.FromBase64String(b64);
                int kichThuoc = SymmetricCrypto.BlockBytes(cboAlgo.Text);
                txtBlocks.Text = "Bản mã đã giải: " + cboAlgo.Text + "-" + cboMode.Text + Environment.NewLine + Environment.NewLine + DinhDangKhoi(cipher, kichThuoc);
                HienTrangThai("Giải mã " + cboAlgo.Text + "-" + cboMode.Text + " thành công.", false);
            }
            catch (Exception ex)
            {
                HienTrangThai("Lỗi: " + ex.Message, true);
                MessageBox.Show(ex.Message, "Lỗi giải mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPlain.Clear();
            txtCipher.Clear();
            txtBlocks.Clear();
            HienTrangThai("Đã xóa nội dung.", false);
        }

        private void btnDemo_Click(object sender, EventArgs e)
        {
            try
            {
                byte[] key = SymmetricCrypto.HexToBytes(txtKey.Text);
                string algo = cboAlgo.Text;
                int kichThuoc = SymmetricCrypto.BlockBytes(algo);

                string khoi = "ABCDEFGHIJKLMNOP".Substring(0, kichThuoc);
                string plain = khoi + khoi + khoi;

                string ecb = SymmetricCrypto.EncryptToBase64(plain, algo, "ECB", key, null);
                byte[] ivNgauNhien = SymmetricCrypto.GenerateIv(algo);
                string cbc = SymmetricCrypto.EncryptToBase64(plain, algo, "CBC", key, ivNgauNhien);

                byte[] ecbBytes = Convert.FromBase64String(ecb);
                byte[] cbcBytes = Convert.FromBase64String(cbc);

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Bản rõ: \"" + khoi + "\" lặp lại 3 lần");
                sb.AppendLine();
                sb.AppendLine("[ECB]");
                sb.Append(DinhDangKhoi(ecbBytes, kichThuoc));
                sb.AppendLine();
                sb.AppendLine("[CBC]");
                sb.Append(DinhDangKhoi(cbcBytes, kichThuoc));
                sb.AppendLine();

                string ketQuaEcb = "Không";
                if (HaiKhoiDauGiong(ecbBytes, kichThuoc))
                    ketQuaEcb = "Có";
                string ketQuaCbc = "Không";
                if (HaiKhoiDauGiong(cbcBytes, kichThuoc))
                    ketQuaCbc = "Có";

                sb.AppendLine("ECB: khối 1 trùng khối 2? " + ketQuaEcb);
                sb.AppendLine("CBC: khối 1 trùng khối 2? " + ketQuaCbc);

                txtBlocks.Text = sb.ToString();
                HienTrangThai("So sánh ECB và CBC với " + algo + " (CBC dùng IV ngẫu nhiên).", false);
            }
            catch (Exception ex)
            {
                HienTrangThai("Lỗi: " + ex.Message, true);
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}