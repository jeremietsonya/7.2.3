using System;
using System.Collections.Generic;

namespace AnagramCheck
{
    internal static class Program
    {
        private static void Main()
        {
            Console.WriteLine(IsAnagram("anagram", "nagaram")); // true
            Console.WriteLine(IsAnagram("rat", "car")); // false
        }

        public static bool IsAnagram(string s, string t)
        {
            if (s == null || t == null) return false;
            if (s.Length != t.Length) return false;

            var counts = new Dictionary<char, int>();
            foreach (var c in s)
            {
                if (counts.ContainsKey(c)) counts[c]++; else counts[c] = 1;
            }
            foreach (var c in t)
            {
                if (!counts.ContainsKey(c)) return false;
                counts[c]--;
                if (counts[c] == 0) counts.Remove(c);
            }
            return counts.Count == 0;
        }
    }
}
