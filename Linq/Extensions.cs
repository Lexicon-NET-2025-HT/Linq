using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Linq;
internal static class Extensions
{
    public static IEnumerable<T> CustomWhere<T>(this IEnumerable<T> source, Func<T, bool> predicate)
    {
        foreach (T item in source)
        {
            if(predicate(item))
                yield return item;
        }
    }

    public static void ForEach<T>(this IEnumerable<T> sourse, Action<T> action)
    {
        foreach(T item in sourse)
                action(item); 
    }
}
