using System.Threading.Tasks;
using UnityEngine;

public class TrackChangeEvent
{
    public string TrackTitle;
    public bool IsPlaying;
}

public class DriveModeChangeEvent
{
    public bool IsSportMode;
}

public class ConnectivityChangeEvent
{
    public bool IsConnected;
}

public class SideBarFeature : BaseFeature, ISideBarFeature, ISideBarFeatureInternal
{
    private SideBarBehaviour _behaviour;
    private ConnectivityService _connectivityService;
    private bool _fallbackOnlineState = true;

    public SideBarFeature(Client client) : base(client) { }

    public async Task InstantiateSideBarFeature()
    {
        ResourceRequest request = Resources.LoadAsync<GameObject>("SideBarView");
        while (!request.isDone) await Task.Yield();

        GameObject prefab = request.asset as GameObject;
        if (prefab == null)
        {
            Debug.LogError("Impossibile trovare 'SideBarView' nella cartella Resources!");
            return;
        }

        GameObject instance = Object.Instantiate(prefab);
        Canvas mainCanvas = _client.MainCanvas;
        instance.transform.SetParent(mainCanvas.transform, false);

        _connectivityService = Object.FindAnyObjectByType<ConnectivityService>();

        _behaviour = instance.GetComponent<SideBarBehaviour>();
        if (_behaviour != null)
        {
            _behaviour.Initialize(this);
            _behaviour.OnConnectionClicked += HandleConnectionToggled;
        }

        var broadcaster = _client.Services.Get<IBroadcaster>();
        broadcaster.Add<TrackChangeEvent>(OnTrackChanged);
        broadcaster.Add<DriveModeChangeEvent>(OnDriveModeChanged);
    }

    private void HandleConnectionToggled()
    {
        bool isNowOnline;
        if (_connectivityService != null)
        {
            isNowOnline = _connectivityService.ToggleConnection();
        }
        else
        {
            _fallbackOnlineState = !_fallbackOnlineState;
            isNowOnline = _fallbackOnlineState;
        }

        if (_behaviour != null)
        {
            _behaviour.SetConnectionVisuals(isNowOnline, true);
        }

        var broadcaster = _client.Services.Get<IBroadcaster>();
        broadcaster.Broadcast(new ConnectivityChangeEvent { IsConnected = isNowOnline });

        string toastMsg = isNowOnline
            ? "Rete 4G attiva: Traffico E45 in tempo reale"
            : "Segnale 4G assente: Mappa E45 in modalità Offline";
        broadcaster.Broadcast(new ShowToastEvent(toastMsg, 2.5f));
    }

    private void OnTrackChanged(TrackChangeEvent evt)
    {
        if (_behaviour != null)
        {
            _behaviour.UpdateMusicWidget(evt.TrackTitle, evt.IsPlaying);
        }
    }

    private void OnDriveModeChanged(DriveModeChangeEvent evt)
    {
        if (_behaviour != null)
        {
            _behaviour.UpdateDriveModeWidget(evt.IsSportMode);
        }
    }

    public Client GetClient() => _client;
}