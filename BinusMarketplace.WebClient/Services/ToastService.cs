namespace BinusMarketplace.WebClient.Services;

public enum ToastType
{
    Success,
    Error,
    Info
}

public class ToastMessage
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Text { get; init; } = string.Empty;
    public ToastType Type { get; init; }
}

public class ToastService
{
    private const int DurationMs = 3500;

    public event Action? OnChange;

    public List<ToastMessage> Messages { get; } = new();

    public void Success(string text) => Show(text, ToastType.Success);

    public void Error(string text) => Show(text, ToastType.Error);

    public void Info(string text) => Show(text, ToastType.Info);

    public void Show(string text, ToastType type)
    {
        var message = new ToastMessage { Text = text, Type = type };
        Messages.Add(message);
        OnChange?.Invoke();
        _ = RemoveLater(message);
    }

    public void Remove(Guid id)
    {
        Messages.RemoveAll(m => m.Id == id);
        OnChange?.Invoke();
    }

    private async Task RemoveLater(ToastMessage message)
    {
        await Task.Delay(DurationMs);
        Remove(message.Id);
    }
}
