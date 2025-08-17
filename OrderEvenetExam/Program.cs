using System;

public class OrderEventArgs: EventArgs
{
    public int OrderID { get; set; }
    public int OrderTotalPrice{ get; set; }
    public string ClientEmail{ get; set; }
    public OrderEventArgs(int OrderID ,int OrderTotalPrice ,string ClientEmail)
    {
        this.OrderID = OrderID;
        this.OrderTotalPrice = OrderTotalPrice;
        this.ClientEmail = ClientEmail;
    }
}

public class Order
{
    public event EventHandler<OrderEventArgs> OnOrderCreated;
    public void CreatOrder(int  OrderID, int OrderTotalPrice , string ClientEmail)
    {
        Console.WriteLine("New Order Created ,Not will Notify everyOne by raising the event");
        if (OnOrderCreated != null)
            OnOrderCreated(this, new OrderEventArgs(OrderID, OrderTotalPrice, ClientEmail));
    }
}

public class EmailServies
{
    public void SubScribe(Order order)
    {
        order.OnOrderCreated += HandleNewOrder;
    }  

    public void UnSubScribe(Order order)
    {
        order.OnOrderCreated -= HandleNewOrder;
    }

    public void HandleNewOrder(object sender , OrderEventArgs e)
    {
        Console.WriteLine($"-------------------Email Service-----------------");
        Console.WriteLine($"SMS Service Object Recived New Order Event");
        Console.WriteLine($"Order Id {e.OrderID}");
        Console.WriteLine($"Order Price {e.OrderTotalPrice}");
        Console.WriteLine($"Email {e.ClientEmail}");
        Console.WriteLine($"\n Send an Email ");
        Console.WriteLine($"-------------------------------------------------");
        Console.WriteLine("\n");
    }
}
public class SMSServies
{
    public void Subscribe(Order order)
    {
        order.OnOrderCreated+=HandleNewOrder;   
    }

    public void UnSubscribe(Order order)
    {
        order.OnOrderCreated -= HandleNewOrder;
    }

    public void HandleNewOrder(object sender, OrderEventArgs e)
    {
        Console.WriteLine($"-------------------SMS Service-----------------");
        Console.WriteLine($"SMS Service Object Recived New Order Event");
        Console.WriteLine($"Order Id {e.OrderID}");
        Console.WriteLine($"Order Price {e.OrderTotalPrice}");
        Console.WriteLine($"Email {e.ClientEmail}");
        Console.WriteLine($"\n Send SMS ");
        Console.WriteLine($"-------------------------------------------------");
        Console.WriteLine("\n");
    }
}

public class ShippingServies
{
    public void Subscribe(Order order)
    {
        order.OnOrderCreated += HandleNewOrder;
    }

    public void UnSubscribe(Order order)
    {
        order.OnOrderCreated -= HandleNewOrder;
    }

    public void HandleNewOrder(object sender, OrderEventArgs e)
    {
        Console.WriteLine($"-------------------Shipping Service-----------------");
        Console.WriteLine($"SMS Service Object Recived New Order Event");
        Console.WriteLine($"Order Id {e.OrderID}");
        Console.WriteLine($"Order Price {e.OrderTotalPrice}");
        Console.WriteLine($"Email {e.ClientEmail}");
        Console.WriteLine($"\n Handle  Shipping ");
        Console.WriteLine($"-------------------------------------------------");
        Console.WriteLine("\n");
    }
}

public class Program
{
    static void Main(string[] args)
    {
        Order order = new Order();
        SMSServies sMSServies = new SMSServies();
        EmailServies emailServies = new EmailServies();
        ShippingServies shippingServies = new ShippingServies();

        sMSServies.Subscribe( order );  
        emailServies.SubScribe(order);
        shippingServies.Subscribe( order );

        order.CreatOrder(1, 2000, "abb@gmail.com");
        shippingServies.UnSubscribe(order);


        order.CreatOrder(1, 4000, "abdullah@gmail.com");


        Console.ReadLine();

    }
}

