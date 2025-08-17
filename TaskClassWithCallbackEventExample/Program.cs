using System;
using System.Threading.Tasks;

public class CustomEventArge : EventArgs
{
    public int param1 {  get; set; }
    public string param2 { get; set; }

    public CustomEventArge(int param1, string param2)
    {
        this.param1 = param1;
        this.param2 = param2;
    }
}

public class Program
{
    public delegate void CallBackEventHandler(object sender, CustomEventArge e);
    public static event CallBackEventHandler CallBackEvent;
    static async Task Main(string[] args)
    {
        CallBackEvent += OnCallBackRecived;
        Task PerformTask = PerformAsyncOperation(CallBackEvent);
        Console.WriteLine("Done , some aother work....!");
        await PerformTask;
        Console.WriteLine("Done !!!");
        Console.ReadKey();
    }

    private static async Task PerformAsyncOperation(CallBackEventHandler callBackEvent)
    {
        await Task.Delay(2000);
        CustomEventArge customEventArge = new CustomEventArge(42, "Hello Abdullah");

        callBackEvent?.Invoke(null,customEventArge);
    }

    static void OnCallBackRecived(object sender, CustomEventArge e)
    {
        Console.WriteLine($"valued recived {e.param1} and {e.param2}");
    }
}

