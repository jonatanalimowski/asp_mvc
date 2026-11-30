namespace ASPMVC.Models;

public class Order
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public CheckoutViewModel Customer { get; set; } = new();
    public List<CartItem> Items { get; set; } = new();
    public decimal DeliveryCost { get; set; }

    public decimal ItemsTotal => Items.Sum(i => i.LineTotal);
    public decimal Total => ItemsTotal + DeliveryCost;

    public static decimal CostOf(DeliveryMethod method) => method switch
    {
        DeliveryMethod.Courier => 15.00m,
        DeliveryMethod.ParcelLocker => 10.00m,
        _ => 0m
    };
}
