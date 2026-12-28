// Evento che qualsiasi Feature può lanciare per mostrare una notifica
public struct ShowToastEvent
{
    public string Message;
    public float Duration;

    public ShowToastEvent(string message, float duration = 2.5f)
    {
        Message = message;
        Duration = duration;
    }
}