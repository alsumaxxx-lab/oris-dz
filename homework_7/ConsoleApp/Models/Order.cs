namespace ConsoleApp.Models;

public class Order
{
    public User Buyer { get; set; }
    public List<Pen> Items { get; set; }
    public bool IsPaid { get; set; }

    public Order(User buyer, List<Pen> items, bool isPaid)
    {
        Buyer = buyer;
        Items = items;
        IsPaid = isPaid;
    }
}
