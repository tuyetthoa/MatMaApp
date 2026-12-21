using System;
using System.IO;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;

namespace MatMaApp.Core
{
    internal static class RsaSigner
    {
       
        private static BigInteger Bam(string vanBan)
        {
            byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(vanBan));
            return new BigInteger(hash, isUnsigned: true, isBigEndian: true);
        }

        
        public static string Ky(string vanBan, BigInteger d, BigInteger n)
        {
            if (n.GetBitLength() <= 256)
                throw new ArgumentException("Khóa phải lớn hơn 256 bit để ký SHA-256 (nên dùng 1024 bit trở lên).");

            BigInteger s = RsaCore.LuyThuaModulo(Bam(vanBan), d, n);
            return Convert.ToBase64String(s.ToByteArray(isUnsigned: true, isBigEndian: true));
        }

       
        public static bool XacMinh(string vanBan, string chuKy, BigInteger e, BigInteger n)
        {
            byte[] bytes;
            try { bytes = Convert.FromBase64String(chuKy.Trim()); }
            catch (FormatException) { return false; }

            var s = new BigInteger(bytes, isUnsigned: true, isBigEndian: true);
            if (s >= n) return false;

            return RsaCore.LuyThuaModulo(s, e, n) == Bam(vanBan);
        }

       
        public static void LuuKhoa(string duongDan, BigInteger n, BigInteger e, BigInteger d)
        {
            string noiDung = $"n={n}\ne={e}\n";
            if (d != 0) noiDung += $"d={d}\n";
            File.WriteAllText(duongDan, noiDung);
        }

        public static (BigInteger n, BigInteger e, BigInteger d) NapKhoa(string duongDan)
        {
            BigInteger n = 0, e = 0, d = 0;
            foreach (string dong in File.ReadAllLines(duongDan))
            {
                string[] phan = dong.Split('=', 2);
                if (phan.Length != 2 || !BigInteger.TryParse(phan[1].Trim(), out BigInteger so))
                    continue;

                switch (phan[0].Trim())
                {
                    case "n": n = so; break;
                    case "e": e = so; break;
                    case "d": d = so; break;
                }
            }

            if (n <= 0 || e <= 0)
                throw new ArgumentException("File khóa không hợp lệ.");
            return (n, e, d);
        }
    }
}