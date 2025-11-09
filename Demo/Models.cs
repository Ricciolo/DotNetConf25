using System.Diagnostics.CodeAnalysis;

namespace Demo;

public partial record Order
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTime CreatedAt { get; init; } = DateTime.Now;
    public List<OrderItem> Items { get; } = [];

    public string Notes { get; set; } = string.Empty;

    public Order()
    {
    }

    partial Order(DateTime createdAt);

    public partial event EventHandler? Completed;
}

public record OrderItem
{
    private readonly string _productName = string.Empty;

    public required string ProductName
    {
        get => _productName;
        init
        {
            ArgumentException.ThrowIfNullOrEmpty(value);
            _productName = value;
        }
    }

    public string ProductName2
    {
        get => field;
        init
        {
            ArgumentException.ThrowIfNullOrEmpty(value);
            field = value;
        }
    }

    public decimal UnitPrice { get; init; }
    public int Quantity { get; set; }
    
    public static OrderItem operator+(OrderItem item, int quantity)
    {
        return item with { Quantity = quantity + quantity };
    }

    public void operator ++()
    {
        Quantity++;
    }

    public void operator --()
    {
        Quantity--;
    }

    public void operator += (int quantity)
    {
        Quantity += quantity;
    }
    
    public void operator -= (int quantity)
    {
        Quantity += quantity;
    }
}