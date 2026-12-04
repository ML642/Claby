using System;

public class Counter
{
    public event EventHandler<CounterChangedEventArgs>? ThresholdReached;

    private int count = 0;

    public void Increment()
    {
        count++;

        if (count == 5)
        {
            ThresholdReached?.Invoke(this, new CounterChangedEventArgs(count, count - 1));
        }
    }
}

public class EventsProgram
{
    public static void Main()
    {
        Counter counter = new Counter();

        counter.ThresholdReached += (sender, e) =>
        {
            Console.WriteLine($"Osiągnięto próg: {e.Value}");
        };

        for (int i = 0; i < 7; i++)
        {
            counter.Increment();
        }
    }
}
public class CounterChangedEventArgs  : EventArgs
{
    public int Value { get; }
    public int prevValue { get; }
    
    public CounterChangedEventArgs(int value , int prev)
    {
        Value = value;
        prevValue = prev;
    }
}






















