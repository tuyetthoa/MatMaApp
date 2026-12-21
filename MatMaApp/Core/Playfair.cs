using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MatMaApp.Core
{
    internal static class Playfair
    {
        private static string Normalize(string s)
        {
            var sb = new StringBuilder();
            foreach (char ch in s.ToUpperInvariant().Replace('Đ', 'D').Normalize(NormalizationForm.FormD))
                if (ch >= 'A' && ch <= 'Z') sb.Append(ch == 'J' ? 'I' : ch);
            return sb.ToString();
        }

        public static char[,] BuildMatrix(string key)
        {
            var chars = (Normalize(key) + "ABCDEFGHIKLMNOPQRSTUVWXYZ").Distinct().ToArray();
            var m = new char[5, 5];
            for (int i = 0; i < 25; i++) m[i / 5, i % 5] = chars[i];
            return m;
        }

      
        public static List<string> SplitPairs(string text)
        {
            string s = Normalize(text);
            var pairs = new List<string>();
            int i = 0;
            while (i < s.Length)
            {
                char a = s[i];
                char filler = a == 'X' ? 'Q' : 'X';
                if (i + 1 < s.Length && s[i + 1] != a)
                {
                    pairs.Add($"{a}{s[i + 1]}");
                    i += 2;
                }
                else
                {
                    pairs.Add($"{a}{filler}");
                    i++;
                }
            }
            return pairs;
        }

        public static string Encrypt(string plain, string key) =>
            Transform(SplitPairs(plain), BuildMatrix(key), 1);

        public static string Decrypt(string cipher, string key)
        {
            string s = Normalize(cipher);
            if (s.Length % 2 != 0)
                throw new ArgumentException("Bản mã phải có số chữ cái chẵn.");
            var pairs = new List<string>();
            for (int i = 0; i < s.Length; i += 2)
            {
                if (s[i] == s[i + 1])
                    throw new ArgumentException("Bản mã không hợp lệ: có cặp chữ trùng nhau.");
                pairs.Add(s.Substring(i, 2));
            }
            return Transform(pairs, BuildMatrix(key), 4);  
        }

        private static string Transform(List<string> pairs, char[,] m, int shift)
        {
            var pos = new Dictionary<char, (int r, int c)>();
            for (int r = 0; r < 5; r++)
                for (int c = 0; c < 5; c++) pos[m[r, c]] = (r, c);

            var sb = new StringBuilder();
            foreach (var p in pairs)
            {
                var a = pos[p[0]];
                var b = pos[p[1]];
                if (a.r == b.r)          
                    sb.Append(m[a.r, (a.c + shift) % 5]).Append(m[b.r, (b.c + shift) % 5]);
                else if (a.c == b.c)     
                    sb.Append(m[(a.r + shift) % 5, a.c]).Append(m[(b.r + shift) % 5, b.c]);
                else                     
                    sb.Append(m[a.r, b.c]).Append(m[b.r, a.c]);
            }
            return sb.ToString();
        }
    }
}