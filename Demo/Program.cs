// See https://aka.ms/new-console-template for more information

using System.Text.RegularExpressions;
using Demo;

var order = new Order
{
    Items = {
        new() { ProductName = "Laptop", UnitPrice = 850m, Quantity = 1 },
        new() { ProductName = "Mouse", UnitPrice = 25m, Quantity = 2 }
    }
};

// ######################
// Extension members
// ######################

// Print: Ciao Mondo
Console.WriteLine("ciao mondo".ToTitleCase());

// Print: 2
Console.WriteLine(order.Items.CountNotNulls());

// Print: 900
Console.WriteLine(order.TotalAmount);

// Extension static member
var empty = Order.CreateEmpty(DateTime.Now);

// ######################
// Implicit span conversions
// ######################
ReadOnlySpan<char> span = "Ciao Mondo";
Span<byte> span2 = stackalloc byte[span.Length];

// ######################
// Unbound generic types and nameof
// ######################

// Print: List
Console.WriteLine(nameof(List<>));

// ######################
// Simple lambda parameters with modifiers
// ######################
TryParse<int> oldParse = (string text, out int result) => Int32.TryParse(text, out result);
TryParse<int> newParse = (text, out result) => int.TryParse(text, out result);

// ######################
// More partial members
// ######################

// See Models.cs

// ######################
// Null-conditional assignment
// ######################

Order? nullOrder  = null;
nullOrder?.Notes = "test";

OrderItem? nullOrderItem = null;
nullOrderItem?.Quantity += 1;

// ######################
// User defined compound assignment
// ######################

var orderItem = order.Items[0];
orderItem += 2;

delegate bool TryParse<T>(string text, out T result);
