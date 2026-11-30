using System;

var publisher = NotificationCenter.Instance;
// برای اصلاح کد اضافه شد
var listeners = new List<TemporaryListener>();

// بلاک try-finally برای اطمینان از آزادسازی منابع ایجاد شد
try
{
    for (int i = 0; i < 1000; i++)
    {
        var listener = new TemporaryListener(publisher, i);
        listener.Start();
        // برای اصلاح کد اضافه شد
        listeners.Add(listener);
    }

    Console.WriteLine("All listeners created.");

    publisher.SendNotification("System update");
}
finally
{
    // برای اصلاح کد اضافه شد
    foreach (var listener in listeners)
    {
        listener.Stop();
    }
    listeners.Clear();
}


// برای اصلاح کد اضافه شد
foreach (var listener in listeners)
{
    listener.Stop();
}
listeners.Clear();

Console.WriteLine("Notification sent.");

public class NotificationCenter
{
    private static readonly NotificationCenter _instance = new();

    public static NotificationCenter Instance => _instance;

    public event Action<string>? NotificationSent;

    public void SendNotification(string message)
    {
        NotificationSent?.Invoke(message);
    }
}

public class TemporaryListener
{
    private readonly NotificationCenter _publisher;
    private readonly int _id;
    private readonly byte[] _buffer;

    public TemporaryListener(NotificationCenter publisher, int id)
    {
        _publisher = publisher;
        _id = id;
        _buffer = new byte[256 * 1024];
    }

    public void Start()
    {
        _publisher.NotificationSent += OnNotificationReceived;
    }

    // برای اصلاح کد اضافه شد
    public void Stop()
    {
        _publisher.NotificationSent -= OnNotificationReceived;
    }

    private void OnNotificationReceived(string message)
    {
        Console.WriteLine($"Listener {_id} received: {message}");
    }
}