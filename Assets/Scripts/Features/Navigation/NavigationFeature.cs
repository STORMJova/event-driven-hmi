using System.Threading.Tasks;
using UnityEngine;

public class NavigationFeature : BaseFeature, INavigationFeature, INavigationFeatureInternal
{
    private NavigationBehaviour _view;
    private ConnectivityService _connectivityService;
    private bool _isSportMode = false;
    private bool _isOnline = true;

    public NavigationFeature(Client client) : base(client) { }

    public async Task InstantiateNavigationFeature()
    {
        ResourceRequest request = Resources.LoadAsync<GameObject>("NavigationView");
        while (!request.isDone) await Task.Yield();

        GameObject prefab = request.asset as GameObject;
        GameObject instance = Object.Instantiate(prefab);
        
        Canvas mainCanvas = _client.MainCanvas;
        instance.transform.SetParent(mainCanvas.transform, false);
        instance.transform.SetAsFirstSibling();

        _connectivityService = Object.FindAnyObjectByType<ConnectivityService>();
        if (_connectivityService != null)
        {
            _isOnline = _connectivityService.isConnected();
        }

        _view = instance.GetComponent<NavigationBehaviour>();
        if (_view != null)
        {
            _view.Initialize(this);
            _view.OnRecalculateRequested += HandleRecalculateRequested;
            _view.Hide();
        }

        var broadcaster = _client.Services.Get<IBroadcaster>();
        broadcaster.Add<ChangeAppEvent>(OnChangeApp);
        broadcaster.Add<DriveModeChangeEvent>(OnDriveModeChanged);
        broadcaster.Add<ConnectivityChangeEvent>(OnConnectivityChanged);
    }

    private void OnChangeApp(ChangeAppEvent evt)
    {
        if (_view == null) return;

        if (evt.TargetApp == AppType.Navigatore) 
        {
            _view.Show();
            _view.UpdateRouteStatus(_isOnline, _isSportMode);
        }
        else
        {
            _view.Hide();
        }
    }

    private void OnDriveModeChanged(DriveModeChangeEvent evt)
    {
        _isSportMode = evt.IsSportMode;
        if (_view != null && _view.gameObject.activeInHierarchy)
        {
            _view.UpdateRouteStatus(_isOnline, _isSportMode);
        }
    }

    private void OnConnectivityChanged(ConnectivityChangeEvent evt)
    {
        _isOnline = evt.IsConnected;
        if (_view != null && _view.gameObject.activeInHierarchy)
        {
            _view.UpdateRouteStatus(_isOnline, _isSportMode);
        }
    }

    private void HandleRecalculateRequested()
    {
        _view.UpdateRouteStatus(_isOnline, _isSportMode);

        var broadcaster = _client.Services.Get<IBroadcaster>();
        if (_isOnline)
        {
            string etaMsg = _isSportMode 
                ? "Traffico E45 libero: Arrivo a Perugia in 26 min (SPORT)" 
                : "Traffico E45 aggiornato (4G): Arrivo a Perugia in 34 min";
            broadcaster.Broadcast(new ShowToastEvent(etaMsg, 2.5f));
        }
        else
        {
            broadcaster.Broadcast(new ShowToastEvent("Segnale 4G assente: uso mappa offline", 2.5f));
        }
    }

    public Client GetClient() => _client;
}