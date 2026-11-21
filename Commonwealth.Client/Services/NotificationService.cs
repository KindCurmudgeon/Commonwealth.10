using Commonwealth.Shared.EndpointDTOs;

public class NotificationService
{
    public event Action<string, string>? OnShowMessage;
    public event Action<ResponseBase>? OnTryResponseAlert;

    public void ShowMessage(string title, string message)
    {
        OnShowMessage?.Invoke(title, message);
    }
    public void ShowResponseAlert(ResponseBase? responseBase)
    {
        if (responseBase is null) {
            string msg = "No Response";
            ShowMessage("API Error", msg);
            return;
        }
        OnTryResponseAlert?.Invoke(responseBase);
    }
    // public void ShowResponseAlert(ResponseBase? responseBase, int? autoClose = null)
    // {
    //     if (responseBase is null) return;
    //     OnTryResponseAlert?.Invoke(responseBase, autoClose);
    // }

}