using UnityEngine;
using System.Threading.Tasks;
using UnityEngine.InputSystem;

public class Client : MonoBehaviour
{
    public static Client Instance { get; private set; }

    public Locator Services { get; private set; }
    public Locator Features { get; private set; }
    public Locator Controllers { get; private set; }
    private float _simulatedSpeed = 0f;
    public Canvas MainCanvas { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        Services = new Locator();
        Features = new Locator();
        Controllers = new Locator();

        InitServices();
    }

    private void Start()
    {
        InitFeatures(); 
    }

    private void InitServices()
    {
        Services.Add<IBroadcaster>(new Broadcaster());
    }

    private async void InitFeatures() 
    {
        Debug.Log("--- Avvio caricamento Features ---"); 

        MainCanvas = FindAnyObjectByType<Canvas>();
        if (MainCanvas == null)
        {
            Debug.LogError("[Client] Nessun Canvas principale trovato in scena!");
            return;
        }
        
        var mediaPlayer = new MediaPlayerFeature(this);
        Features.Add<IMediaPlayerFeature>(mediaPlayer);
        await mediaPlayer.InstantiateMediaPlayerFeature();

        var menu = new MenuFeature(this);
        Features.Add<IMenuFeature>(menu);
        await menu.InstantiateMenuFeature(); 

        var toast = new ToastFeature(this);
        Features.Add<IToastFeature>(toast);
        await toast.InstantiateToastFeature();

        var telemetry = new TelemetryFeature(this);
        Features.Add<ITelemetryFeature>(telemetry);
        await telemetry.InstantiateTelemetryFeature();

        var settings = new SettingsFeature(this);
        Features.Add<ISettingsFeature>(settings);
        await settings.InstantiateSettingsFeature();

        var navigation = new NavigationFeature(this);
        Features.Add<INavigationFeature>(navigation);
        await navigation.InstantiateNavigationFeature();

        var sideBarFeature = new SideBarFeature(this);
        await sideBarFeature.InstantiateSideBarFeature();
        
        Debug.Log("--- Tutte le Feature sono operative! ---");
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            Services.Get<IBroadcaster>().Broadcast(new NetworkErrorEvent()); 
        }

        bool speedChanged = false;

        if (Keyboard.current.wKey.isPressed) 
        { 
            _simulatedSpeed += Time.deltaTime * 30f; 
            speedChanged = true; 
        }

        else if (_simulatedSpeed > 0) 
        { 
            _simulatedSpeed -= Time.deltaTime * 15f; 
            speedChanged = true; 
        }

        _simulatedSpeed = Mathf.Clamp(_simulatedSpeed, 0, 130); 

        if (speedChanged)
        {
            Services.Get<IBroadcaster>().Broadcast(new SpeedUpdateEvent { Speed = Mathf.RoundToInt(_simulatedSpeed) });
        }
    }
}