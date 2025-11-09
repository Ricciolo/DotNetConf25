namespace Demo;

partial record Order
{
    partial Order(DateTime createdAt)
    {
        Id = Guid.CreateVersion7(createdAt);
        CreatedAt = createdAt;
    }

    public partial event EventHandler? Completed
    {
        add {}
        remove {}
    }
}