using System.Globalization;

namespace Demo;

public static class Extensions
{
    public static string ToTitleCase(this string source)
    {
        return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(source);
    }

    public static int CountNotNulls<T>(this IEnumerable<T?> source)
        where T : class
    {
        return source.Count(s => s != null);
    }
    
    extension(string source)
    {
        public string ToTitleCase2()
        {
            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(source);
        }
    }

    extension<T>(IEnumerable<T?> source)
        where T : class
    {
        public int CountNotNulls2() => source.Count(s => s != null);
    }

    extension(Order order)
    {
        public decimal TotalAmount => order.Items.Sum(i => i.UnitPrice * i.Quantity);
        
        public int TotalQuantity => order.Items.Sum(i => i.Quantity);
        
        public static Order CreateEmpty(DateTime createdAt) =>  new () { CreatedAt = createdAt};
    }
}