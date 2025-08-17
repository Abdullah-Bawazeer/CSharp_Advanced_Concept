using System;

public class TemperatureChangedEventArgs :EventArgs
{
    public double OldTemperature { get;  }
    public double NewTemperature { get; }
    public double Diffrence { get; }
    public TemperatureChangedEventArgs(double OldTemperature, double NewTemperature )
    {
        this.OldTemperature = OldTemperature;
        this.NewTemperature = NewTemperature;
        this.Diffrence = NewTemperature - OldTemperature;
    }
}
   
public class Thermostat
{
    public event EventHandler<TemperatureChangedEventArgs> TemperatureChanged;
    public double OldTemperature;
    public double CurrentTemperature;

    public void setTemperature(double NewTemperature)
    {
        if (NewTemperature != OldTemperature) 
        {
            OldTemperature = CurrentTemperature;
            CurrentTemperature = NewTemperature;
            OnTemepratureChange(OldTemperature, CurrentTemperature);
        }
    }

    public void OnTemepratureChange(double OldTemperature, double NewTemperature)
    {
        OnTemepratureChange(new TemperatureChangedEventArgs(OldTemperature, NewTemperature));
    }

    protected virtual void OnTemepratureChange(TemperatureChangedEventArgs e)
    {
        TemperatureChanged?.Invoke(this, e);
    }
}

public class Display
{
    public void Subscribe(Thermostat thermostat)
    {
        thermostat.TemperatureChanged += HandelTemperatureChnage;
    }
    public void HandelTemperatureChnage(object sender , TemperatureChangedEventArgs e)
    {
        Console.WriteLine("\n\n Temperature Chnage : ");
        Console.WriteLine($" Temperature Chnage  from {e.OldTemperature}");
        Console.WriteLine($" Temperature Chnage to {e.NewTemperature}");
        Console.WriteLine($" Temperature Differance  {e.Diffrence}");
    }
}
public class Program
{
    static void Main(string[] args)
    {
        Thermostat thermostat = new Thermostat();
        Display display = new Display();
        display.Subscribe(thermostat);
        thermostat.setTemperature(25);
        thermostat.setTemperature(30);
        //thermostat.setTemperature(30);
        //thermostat.setTemperature(30);
        //thermostat.setTemperature(30);
        //thermostat.setTemperature(30);

        Console.ReadLine();
    }
}




