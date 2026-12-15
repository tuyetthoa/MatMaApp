using System;
using System.Security.Cryptography;
using System.Text;

namespace MatMaApp.Core
{
    public static class SymmetricCrypto
    {
        public static int[] KeySizesBits(string algo)
        {
            if (algo == "DES")
                return new int[] { 64 };
            return new int[] { 128, 192, 256 };
        }

        public static int BlockBytes(string algo)
        {
            if (algo == "DES")
                return 8;
            return 16;
        }

        public static byte[] GenerateKey(int bits)
        {
            byte[] key = new byte[bits / 8];
            RandomNumberGenerator.Fill(key);
            return key;
        }

        public static byte[] GenerateIv(string algo)
        {
            byte[] iv = new byte[BlockBytes(algo)];
            RandomNumberGenerator.Fill(iv);
            return iv;
        }

        public static string ToHex(byte[] data)
        {
            return Convert.ToHexString(data);
        }

        public static byte[] HexToBytes(string hex)
        {
            if (hex == null)
                hex = "";
            hex = hex.Replace(" ", "").Replace("-", "").Trim();

            if (hex.Length == 0)
                throw new ArgumentException("Chưa nhập giá trị Hex.");
            if (hex.Length % 2 != 0)
                throw new ArgumentException("Chuỗi Hex phải có số ký tự chẵn.");

            try
            {
                return Convert.FromHexString(hex);
            }
            catch (FormatException)
            {
                throw new ArgumentException("Chuỗi Hex chỉ được chứa ký tự 0-9 và A-F.");
            }
        }

        private static SymmetricAlgorithm TaoThuatToan(string algo, string mode, byte[] key, byte[] iv)
        {
            SymmetricAlgorithm alg;

            if (algo == "DES")
            {
                if (key.Length != 8)
                    throw new ArgumentException("Khóa DES phải đúng 8 byte (16 ký tự Hex), hiện có " + key.Length + " byte.");
                alg = DES.Create();
            }
            else
            {
                if (key.Length != 16 && key.Length != 24 && key.Length != 32)
                    throw new ArgumentException("Khóa AES phải 16, 24 hoặc 32 byte (32/48/64 ký tự Hex), hiện có " + key.Length + " byte.");
                alg = Aes.Create();
            }

            alg.Padding = PaddingMode.PKCS7;
            alg.Key = key;

            if (mode == "CBC")
            {
                int need = BlockBytes(algo);
                if (iv == null || iv.Length != need)
                    throw new ArgumentException("IV của " + algo + " phải đúng " + need + " byte (" + (need * 2) + " ký tự Hex).");
                alg.Mode = CipherMode.CBC;
                alg.IV = iv;
            }
            else
            {
                alg.Mode = CipherMode.ECB;
            }

            return alg;
        }

        public static string EncryptToBase64(string plainText, string algo, string mode, byte[] key, byte[] iv)
        {
            if (plainText == null)
                plainText = "";

            byte[] data = Encoding.UTF8.GetBytes(plainText);
            byte[] cipher;

            using (SymmetricAlgorithm alg = TaoThuatToan(algo, mode, key, iv))
            using (ICryptoTransform enc = alg.CreateEncryptor())
            {
                cipher = enc.TransformFinalBlock(data, 0, data.Length);
            }

            return Convert.ToBase64String(cipher);
        }

        public static string DecryptFromBase64(string cipherBase64, string algo, string mode, byte[] key, byte[] iv)
        {
            byte[] cipher;

            try
            {
                cipher = Convert.FromBase64String(cipherBase64.Trim());
            }
            catch (FormatException)
            {
                throw new ArgumentException("Bản mã không phải Base64 hợp lệ.");
            }

            byte[] plain;

            using (SymmetricAlgorithm alg = TaoThuatToan(algo, mode, key, iv))
            using (ICryptoTransform dec = alg.CreateDecryptor())
            {
                try
                {
                    plain = dec.TransformFinalBlock(cipher, 0, cipher.Length);
                }
                catch (CryptographicException)
                {
                    throw new ArgumentException("Giải mã thất bại: sai khóa, sai IV, sai chế độ hoặc bản mã bị sửa.");
                }
            }

            return Encoding.UTF8.GetString(plain);
        }
    }
}