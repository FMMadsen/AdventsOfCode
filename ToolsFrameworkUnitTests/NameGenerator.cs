using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace ToolsFrameworkUnitTests
{
    internal static class NameGenerator
    {
        private static readonly char[] Consonants = "BCDFGHJKLMNPRSTVWZ".ToCharArray(); // 18 (Q & X left out)
        private static readonly char[] Vowels = "AEIOUY".ToCharArray();                   // 6
        private static readonly string[] _names;
        private static int _nextPointer = 0;

        static NameGenerator()
        {
            int count = 800;

            // 20 * 5 * 20 = 2000 possible CVC names, so 800 unique ones always fit.
            var all = new List<string>(Consonants.Length * Vowels.Length * Consonants.Length);

            foreach (var c1 in Consonants)
                foreach (var v in Vowels)
                    foreach (var c2 in Consonants)
                        all.Add($"{c1}{v}{c2}");

            if (count > all.Count)
                throw new ArgumentOutOfRangeException(nameof(count), $"Max {all.Count} unique names.");

            Random.Shared.Shuffle(CollectionsMarshal.AsSpan(all)); // .NET 8+
            _names = all.GetRange(0, count).ToArray();
        }

        public static string GetName()
        {
            return _names[_nextPointer++];
        }
    }
}