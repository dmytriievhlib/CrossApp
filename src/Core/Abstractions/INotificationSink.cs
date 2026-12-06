namespace Core.Abstractions;

public interface INotificationSink
{
    public void Notify(string message);
}
