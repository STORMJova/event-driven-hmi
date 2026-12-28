using UnityEngine;
using UnityEngine.UI;
using System;
using DG.Tweening;

public class SettingsBehaviour : BaseMonoBehaviour<ISettingsFeatureInternal>
{
    [Header("Bottoni Schede")]
    [SerializeField] private Button _audioButton;
    [SerializeField] private Button _displayButton;

    [Header("Pannelli Contenitori")]
    [SerializeField] private GameObject _audioPanel;
    [SerializeField] private GameObject _displayPanel;

    [Header("Slider Controlli")]
    [SerializeField] private Slider _volumeSlider;
    [SerializeField] private Slider _brightnessSlider;

    public event Action<float> OnVolumeChanged;
    public event Action<float> OnBrightnessChanged;

    private CanvasGroup _canvasGroup;
    private float _currentNormalizedVolume = 1f;
    private float _currentNormalizedBrightness = 1f;

    private readonly Color _activeTabColor = new Color(0f, 0.82f, 1f, 1f);
    private readonly Color _inactiveTabColor = new Color(0.15f, 0.18f, 0.24f, 1f);

    protected override void ManagedAwake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        if (_canvasGroup == null) _canvasGroup = gameObject.AddComponent<CanvasGroup>();

        if (_audioButton != null) _audioButton.onClick.AddListener(ShowAudio);
        if (_displayButton != null) _displayButton.onClick.AddListener(ShowDisplay);

        if (_volumeSlider == null && _audioPanel != null)
            _volumeSlider = _audioPanel.GetComponentInChildren<Slider>(true);

        if (_brightnessSlider == null && _displayPanel != null)
            _brightnessSlider = _displayPanel.GetComponentInChildren<Slider>(true);

        if (_volumeSlider != null)
        {
            _volumeSlider.onValueChanged.AddListener((_) =>
            {
                _currentNormalizedVolume = _volumeSlider.normalizedValue;
                OnVolumeChanged?.Invoke(_currentNormalizedVolume);
            });
        }

        if (_brightnessSlider != null)
        {
            _brightnessSlider.onValueChanged.AddListener((_) =>
            {
                _currentNormalizedBrightness = _brightnessSlider.normalizedValue;
                OnBrightnessChanged?.Invoke(_currentNormalizedBrightness);
            });
        }

        gameObject.SetActive(false);
    }

    public void SetInitialValues(float normalizedVolume, float normalizedBrightness)
    {
        _currentNormalizedVolume = Mathf.Clamp01(normalizedVolume);
        _currentNormalizedBrightness = Mathf.Clamp01(normalizedBrightness);
        SyncSlidersVisuals();
    }

    private void SyncSlidersVisuals()
    {
        if (_volumeSlider != null)
        {
            float targetVol = Mathf.Lerp(_volumeSlider.minValue, _volumeSlider.maxValue, _currentNormalizedVolume);
            _volumeSlider.SetValueWithoutNotify(targetVol);
        }

        if (_brightnessSlider != null)
        {
            float targetBright = Mathf.Lerp(_brightnessSlider.minValue, _brightnessSlider.maxValue, _currentNormalizedBrightness);
            _brightnessSlider.SetValueWithoutNotify(targetBright);
        }
    }

    public void Show()
    {
        gameObject.SetActive(true);
        if (_canvasGroup == null) _canvasGroup = GetComponent<CanvasGroup>();

        _canvasGroup.DOKill();
        transform.DOKill();

        transform.localScale = Vector3.one * 0.94f;
        transform.DOScale(1f, 0.35f).SetEase(Ease.OutBack);
        _canvasGroup.alpha = 0f;
        _canvasGroup.DOFade(1f, 0.3f);

        SyncSlidersVisuals();
        ShowAudio();
    }

    public void Hide()
    {
        if (!gameObject.activeInHierarchy) return;
        if (_canvasGroup == null) _canvasGroup = GetComponent<CanvasGroup>();

        _canvasGroup.DOKill();
        transform.DOKill();

        transform.DOScale(0.95f, 0.2f).SetEase(Ease.InQuad);
        _canvasGroup.DOFade(0f, 0.2f).OnComplete(() => gameObject.SetActive(false));
    }

    private void ShowAudio()
    {
        PunchTab(_audioButton);
        if (_displayPanel != null) _displayPanel.SetActive(false);
        if (_audioPanel != null)
        {
            _audioPanel.SetActive(true);
            SyncSlidersVisuals();
            AnimateSubPanel(_audioPanel.transform);
        }
        UpdateTabVisuals(true);
    }

    private void ShowDisplay()
    {
        PunchTab(_displayButton);
        if (_audioPanel != null) _audioPanel.SetActive(false);
        if (_displayPanel != null)
        {
            _displayPanel.SetActive(true);
            SyncSlidersVisuals();
            AnimateSubPanel(_displayPanel.transform);
        }
        UpdateTabVisuals(false);
    }

    private void AnimateSubPanel(Transform panelTransform)
    {
        panelTransform.DOKill();
        panelTransform.localScale = Vector3.one * 0.92f;
        panelTransform.DOScale(1f, 0.25f).SetEase(Ease.OutBack);
    }

    private void PunchTab(Button btn)
    {
        if (btn == null) return;
        btn.transform.DOKill();
        btn.transform.localScale = Vector3.one;
        btn.transform.DOPunchScale(Vector3.one * 0.1f, 0.2f, 5, 0.5f);
    }

    private void UpdateTabVisuals(bool isAudioActive)
    {
        if (_audioButton != null && _audioButton.targetGraphic != null)
            _audioButton.targetGraphic.color = isAudioActive ? _activeTabColor : _inactiveTabColor;

        if (_displayButton != null && _displayButton.targetGraphic != null)
            _displayButton.targetGraphic.color = !isAudioActive ? _activeTabColor : _inactiveTabColor;
    }
}