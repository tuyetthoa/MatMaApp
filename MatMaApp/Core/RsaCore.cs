using System;
using System.Numerics;
using System.Security.Cryptography;

namespace MatMaApp.Core
{
    internal static class RsaCore
    {
        public static BigInteger EuclidMoRong(BigInteger a, BigInteger b, out BigInteger x, out BigInteger y)
        {
            BigInteger x0 = 1, y0 = 0, x1 = 0, y1 = 1;

            while (b != 0)
            {
                BigInteger thuong = a / b;

                BigInteger du = a - thuong * b;
                a = b;
                b = du;

                BigInteger xMoi = x0 - thuong * x1;
                x0 = x1;
                x1 = xMoi;

                BigInteger yMoi = y0 - thuong * y1;
                y0 = y1;
                y1 = yMoi;
            }

            x = x0;
            y = y0;
            return a;
        }

        public static BigInteger NghichDaoModulo(BigInteger a, BigInteger m)
        {
            BigInteger ucln = EuclidMoRong(((a % m) + m) % m, m, out BigInteger x, out BigInteger _);
            if (ucln != 1)
                throw new ArgumentException("Không tồn tại nghịch đảo vì a và m không là số nguyên tố cùng nhau");

            return ((x % m) + m) % m;
        }

        public static BigInteger LuyThuaModulo(BigInteger coSo, BigInteger soMu, BigInteger modulo)
        {
            if (modulo == 1) return 0;

            BigInteger ketQua = 1;
            coSo = coSo % modulo;

            while (soMu > 0)
            {
                if (!soMu.IsEven)
                    ketQua = (ketQua * coSo) % modulo;

                coSo = (coSo * coSo) % modulo;
                soMu >>= 1;
            }

            return ketQua;
        }

        private static BigInteger SinhSoNgauNhien(BigInteger nhoNhat, BigInteger lonNhat)
        {
            BigInteger khoang = lonNhat - nhoNhat + 1;
            byte[] mang = new byte[khoang.GetByteCount(isUnsigned: true) + 8];
            RandomNumberGenerator.Fill(mang);

            BigInteger so = new BigInteger(mang, isUnsigned: true);
            return (so % khoang) + nhoNhat;
        }

        public static bool LaSoNguyenTo(BigInteger n, int soVong = 20)
        {
            if (n < 2) return false;

            int[] soNguyenToNho = { 2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37 };
            foreach (int p in soNguyenToNho)
            {
                if (n == p) return true;
                if (n % p == 0) return false;
            }

            BigInteger d = n - 1;
            int r = 0;
            while (d.IsEven)
            {
                d >>= 1;
                r++;
            }

            for (int i = 0; i < soVong; i++)
            {
                BigInteger a = SinhSoNgauNhien(2, n - 2);
                BigInteger x = LuyThuaModulo(a, d, n);

                if (x == 1 || x == n - 1) continue;

                bool laHopSo = true;
                for (int j = 1; j < r; j++)
                {
                    x = (x * x) % n;
                    if (x == n - 1)
                    {
                        laHopSo = false;
                        break;
                    }
                }

                if (laHopSo) return false;
            }

            return true;
        }

        public static BigInteger SinhSoNguyenTo(int soBit)
        {
            if (soBit < 8)
                throw new ArgumentException("Số bit phải từ 8 trở lên");

            while (true)
            {
                byte[] mang = new byte[(soBit + 7) / 8];
                RandomNumberGenerator.Fill(mang);

                BigInteger so = new BigInteger(mang, isUnsigned: true);
                so &= (BigInteger.One << soBit) - 1;

                so |= BigInteger.One << (soBit - 1);
                so |= BigInteger.One << (soBit - 2);
                so |= 1;

                if (LaSoNguyenTo(so)) return so;
            }
        }

        public static (BigInteger n, BigInteger e, BigInteger d) SinhKhoa(int soBit)
        {
            if (soBit < 32)
                throw new ArgumentException("Độ dài khóa phải từ 32 bit trở lên");

            int bitP = soBit / 2;
            int bitQ = soBit - bitP;
            BigInteger e = 65537;

            while (true)
            {
                BigInteger p = SinhSoNguyenTo(bitP);
                BigInteger q = SinhSoNguyenTo(bitQ);
                if (p == q) continue;

                BigInteger n = p * q;
                BigInteger phi = (p - 1) * (q - 1);

                if (EuclidMoRong(e, phi, out _, out _) != 1) continue;

                BigInteger d = NghichDaoModulo(e, phi);
                return (n, e, d);
            }
        }
    }
}