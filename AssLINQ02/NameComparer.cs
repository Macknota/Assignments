using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssLINQ02
{
    internal class NameComparer : IEqualityComparer<string>
    {
        public bool Equals(string? x, string? y)
        {
            if (x == null || y == null) return false;
            if (x.Length != y.Length) return false;

            var sortedX = String.Concat(x.OrderBy(c => c));
            var sortedY = String.Concat(y.OrderBy(c => c));

            return sortedX == sortedY;

        }

        public int GetHashCode([DisallowNull] string obj)
        {
            return String.Concat(obj.OrderBy(c => c)).GetHashCode();
        }
    }
}
