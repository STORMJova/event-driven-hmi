using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class SettingsFeature : BaseFeature, ISettingsFeature, ISettingsFeatureInternal
{
    private const string VolumePrefKey = "Dashboard_Volume";
    private const string BrightnessPrefKey = "Dashboard_Brightness";

    private SettingsBehaviour _view;
    private Image _brightnessOverlay;

    public SettingsFeature(Client client) : base(client) { }

    public async Task InstantiateSettingsFeature() 
    {
        ResourceRequest request = Resources.LoadAsync<GameObject>("SettingsView");
        while (!request.isDone) await Task.Yield();

        GameObject prefab = request.asset as GameObject;
        GameObject instance = Object.Instantiate(prefab);
        
        Canvas mainCanvas = Object.FindAnyObjectByType<Canvas>();
        instance.transform.SetParent(mainCanvas.transform, false);

        CreateBrightnessOverlay(mainCanvas.transform);

        float savedVolume = PlayerPrefs.GetFloat(VolumePrefKey, 1f);
        float savedBrightness = Mathf.Clamp(PlayerPrefs.GetFloat(BrightnessPrefKey, 1f), 0.1f, 1f);

        _view = instance.GetComponent<SettingsBehaviour>();
        if (_view != null)
        {
            _view.Initialize(this);
            _view.SetInitialValues(savedVolume, savedBrightness);
            _view.OnVolumeChanged += HandleVolumeChanged;
            _view.OnBrightnessChanged += HandleBrightnessChanged;
        }

        ApplyVolume(savedVolume);
        ApplyBrightness(savedBrightness);

        var broadcaster = _client.Services.Get<IBroadcaster>();
        broadcaster.Add<ChangeAppEvent>(OnChangeApp);
    }

    private void CreateBrightnessOverlay(Transform canvasTransform)
    {
        GameObject overlayObj = new GameObject("BrightnessOverlay");
        overlayObj.transform.SetParent(canvasTransform, false);
        
        RectTransform rect = overlayObj.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;

        Canvas overlayCanvas = overlayObj.AddComponent<Canvas>();
        overlayCanvas.overrideSorting = true;
        overlayCanvas.sortingOrder = 999;

        _brightnessOverlay = overlayObj.AddComponent<Image>();
        _brightnessOverlay.color = new Color(0f, 0f, 0f, 0f);
        _brightnessOverlay.raycastTarget = false;
    }

    private void OnChangeApp(ChangeAppEvent evt)
    {
        if (_view == null) return;

        if (evt.TargetApp == AppType.Impostazioni)
        {
            _view.Show();
        }
        else
        {
            _view.Hide();
        }
    }

    private void HandleVolumeChanged(float newVolume)
    {
        ApplyVolume(newVolume);
        PlayerPrefs.SetFloat(VolumePrefKey, newVolume);
        PlayerPrefs.Save();
    }

    private void HandleBrightnessChanged(float newBrightness)
    {
        ApplyBrightness(newBrightness);
        PlayerPrefs.SetFloat(BrightnessPrefKey, newBrightness);
        PlayerPrefs.Save();
    }

    private void ApplyVolume(float volume)
    {
        AudioListener.volume = volume;

        var broadcaster = _client.Services.Get<IBroadcaster>();
        broadcaster.Broadcast(new VolumeChangeEvent { Volume = volume });
    }

    private void ApplyBrightness(float brightness)
    {
        if (_brightnessOverlay != null)
        {
            float darknessAlpha = (1f - Mathf.Clamp01(brightness)) * 0.88f;
            _brightnessOverlay.color = new Color(0f, 0f, 0f, darknessAlpha);
        }
    }

    public Client GetClient() => _client;
}