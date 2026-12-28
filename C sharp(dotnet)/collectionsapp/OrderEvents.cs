class OrderService
{
    public event Action<string>? orderPlaced;
    public void PlaceOrder(string product)
    {
        Console.WriteLine($"Order Placed : {product}");

        //raising Event 
        orderPlaced?.Invoke(product);
    }
}


class ProgramClass
{
    void SendMail(string product)
    {
        Console.WriteLine($"Email sent for {product}");
    }

    void SendSMS(string product)
    {
        Console.WriteLine($"SMS sent for {product}");
    }

    public void order()
    {
        OrderService order=new();
        order.orderPlaced+=SendMail;
        order.orderPlaced+=SendSMS;

        order.PlaceOrder("Laptop");
        order.orderPlaced-=SendSMS;
    }
}