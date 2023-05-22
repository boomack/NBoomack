using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Boomack.Client
{
    public static class CollectionEquality
    {
        public static bool EqualsDeep<TKey, TValue>(this IDictionary<TKey, TValue> dict, IDictionary<TKey, TValue> other)
        {
            if (dict == null && other == null) return true;
            if (dict == null || other == null) return false;
            return dict.Count == other.Count && !dict.Except(other).Any();
        }

        public static bool EqualsDeep<T>(this IList<T> list, IList<T> other)
        {
            if (list == null && other == null) return true;
            if (list == null || other == null) return false;
            return list.Count == other.Count && list.SequenceEqual(other);
        }

        public static int GetDeepHashCode<TKey, TValue>(this IDictionary<TKey, TValue> dict)
        {
            if (dict == null) return 0;
            int hashCode = 872998612;
            hashCode = hashCode * -1521134295 + dict.Count.GetHashCode();
            foreach (var kvp in dict)
            {
                hashCode = hashCode * -1521134295 + (kvp.Key?.GetHashCode() ?? 0);
                hashCode = hashCode * -1521134295 + (kvp.Value?.GetHashCode() ?? 0);
            }
            return hashCode;
        }

        public static int GetDeepHashCode<T>(this IList<T> list)
        {
            if (list == null) return 0;
            int hashCode = 206377861;
            hashCode = hashCode * -1521134295 + list.Count.GetHashCode();
            foreach (var item in list)
            {
                hashCode = hashCode * -1521134295 + (item?.GetHashCode() ?? 0);
            }
            return hashCode;
        }
    }
}
