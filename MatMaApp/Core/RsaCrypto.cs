using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MatMaApp.Core
{
    internal static class RsaCrypto
    {
        public static string MaHoa(string vanBan, BigInteger e, BigInteger n)
        {
            if (string.IsNullOrEmpty(vanBan)) return "";

            int doDaiN = n.GetByteCount(isUnsigned: true);
            if (doDaiN < 3)
                throw new ArgumentException("Khóa quá nhỏ để mã hóa văn bản");

            int kichThuocKhoi = doDaiN - 2;
            byte[] duLieu = Encoding.UTF8.GetBytes(vanBan);

            List<string> cacKhoi = new List<string>();
            for (int viTri = 0; viTri < duLieu.Length; viTri += kichThuocKhoi)
            {
                int doDai = Math.Min(kichThuocKhoi, duLieu.Length - viTri);

                byte[] khoi = new byte[doDai + 1];
                khoi[0] = 0x01;
                Array.Copy(duLieu, viTri, khoi, 1, doDai);

                BigInteger m = new BigInteger(khoi, isUnsigned: true, isBigEndian: true);
                BigInteger c = RsaCore.LuyThuaModulo(m, e, n);
                cacKhoi.Add(c.ToString());
            }

            return string.Join(" ", cacKhoi);
        }

        public static string GiaiMa(string banMa, BigInteger d, BigInteger n)
        {
            if (string.IsNullOrWhiteSpace(banMa)) return "";

            string[] cacKhoi = banMa.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            List<byte> duLieu = new List<byte>();

            foreach (string khoi in cacKhoi)
            {
                BigInteger c = BigInteger.Parse(khoi);
                BigInteger m = RsaCore.LuyThuaModulo(c, d, n);

                byte[] byteKhoi = m.ToByteArray(isUnsigned: true, isBigEndian: true);

                for (int i = 1; i < byteKhoi.Length; i++)
                    duLieu.Add(byteKhoi[i]);
            }

            return Encoding.UTF8.GetString(duLieu.ToArray());
        }
    }
}