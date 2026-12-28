public enum AppType
{
    Nessuna,
    Musica,
    Navigatore,
    Impostazioni,
    Telemetria
}

public struct ChangeAppEvent 
{ 
    public AppType TargetApp; 
}