using System.Threading.Tasks;
using UnityEngine;

public class TelemetryFeature : BaseFeature, ITelemetryFeature, ITelemetryFeatureInternal
{
    private TelemetryBehaviour _view;
    private bool _isEngineSimulationRunning;
    private bool _isSportMode = false;

    public TelemetryFeature(Client client) : base(client) { }

    public async Task InstantiateTelemetryFeature() 
    {
        ResourceRequest request = Resources.LoadAsync<GameObject>("TelemetryView");
        while (!request.isDone) await Task.Yield();

        GameObject prefab = request.asset as GameObject;
        GameObject instance = Object.Instantiate(prefab);
        
        Canvas mainCanvas = Object.FindAnyObjectByType<Canvas>();
        instance.transform.SetParent(mainCanvas.transform, false);
        instance.transform.SetAsFirstSibling();

        _view = instance.GetComponent<TelemetryBehaviour>();
        if (_view != null)
        {
            _view.Initialize(this);
            _view.OnDriveModeToggled += HandleDriveModeToggled;
            _view.Hide();
        }

        var broadcaster = _client.Services.Get<IBroadcaster>();
        broadcaster.Add<ChangeAppEvent>(OnChangeApp);

        StartMockEngine();
    }

    private void HandleDriveModeToggled()
    {
        _isSportMode = !_isSportMode;

        if (_view != null)
        {
            _view.SetSportModeVisuals(_isSportMode);
        }

        var broadcaster = _client.Services.Get<IBroadcaster>();
        broadcaster.Broadcast(new DriveModeChangeEvent { IsSportMode = _isSportMode });

        string toastMsg = _isSportMode ? "Modalità SPORT Attiva" : "Modalità ECO Attiva";
        broadcaster.Broadcast(new ShowToastEvent(toastMsg, 2f));
    }

    private void OnChangeApp(ChangeAppEvent evt)
    {
        if (_view == null) return;

        if (evt.TargetApp == AppType.Telemetria) _view.Show();
        else _view.Hide();
    }

    private async void StartMockEngine()
    {
        _isEngineSimulationRunning = true;
        float timer = 0f;

        while (_isEngineSimulationRunning && Application.isPlaying)
        {
            timer += _isSportMode ? 0.18f : 0.1f;
            
            int maxSpeed = _isSportMode ? 215 : 130;
            int currentSpeed = (int)(Mathf.Abs(Mathf.Sin(timer * 0.5f)) * maxSpeed);
            
            int baseRpm = _isSportMode ? 2800 : 800;
            int currentRpm = Mathf.Clamp(baseRpm + (currentSpeed * 32) + (int)(Mathf.PingPong(timer * 150, 250)), 800, 7900);
            int currentGear = Mathf.Clamp(currentSpeed / (_isSportMode ? 32 : 20) + 1, 1, 6);

            if (_view != null)
            {
                _view.UpdateTelemetryText(currentSpeed, currentRpm, currentGear.ToString());
            }

            await Task.Delay(100);
        }
    }

    public Client GetClient() => _client;
}