using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class TelemetryBehaviour : BaseMonoBehaviour<ITelemetryFeatureInternal>
{
    [SerializeField] private TextMeshProUGUI _speedText;
    [SerializeField] private TextMeshProUGUI _rpmText;
    [SerializeField] private TextMeshProUGUI _gearText;
    
    [Header("Visual Effects & Controls")]
    [SerializeField] private Image _rpmGauge;
    [SerializeField] private Button _sportModeButton;
    private float _maxRpm = 8000f;

    public event Action OnDriveModeToggled;

    private CanvasGroup _canvasGroup;
    private string _lastGear = "";
    private bool _isSportMode = false;
    private TextMeshProUGUI _centerLabel;
    private TextMeshProUGUI _buttonText;

    private int _currentSpeedVal;
    private int _currentRpmVal;

    protected override void ManagedAwake()
    { 
        _canvasGroup = GetComponent<CanvasGroup>();
        if (_canvasGroup == null) _canvasGroup = gameObject.AddComponent<CanvasGroup>();
        _canvasGroup.alpha = 0f;

        ConfigureText(_speedText);
        ConfigureText(_gearText);

        if (_rpmText != null)
        {
            ConfigureText(_rpmText);
            _centerLabel = _rpmText; 
        }

        foreach (var tmp in GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            if (tmp != _speedText && tmp != _rpmText && tmp != _gearText)
            {
                if (_sportModeButton == null || tmp.transform.parent != _sportModeButton.transform)
                {
                    tmp.gameObject.SetActive(false);
                }
            }
        }

        if (_sportModeButton != null)
        {
            _buttonText = _sportModeButton.GetComponentInChildren<TextMeshProUGUI>();
            _sportModeButton.onClick.AddListener(() => OnDriveModeToggled?.Invoke());
        }

        UpdateSportButtonStyle();
    }

    public void SetSportModeVisuals(bool isSport)
    {
        _isSportMode = isSport;

        if (_rpmGauge != null)
        {
            _rpmGauge.transform.DOKill();
            _rpmGauge.transform.localScale = Vector3.one;
            _rpmGauge.transform.DOPunchScale(Vector3.one * 0.08f, 0.3f, 6, 0.5f);
        }

        RefreshCenterDisplay();
        UpdateSportButtonStyle();
    }

    private void RefreshCenterDisplay()
    {
        if (_centerLabel == null) return;
        _centerLabel.text = $"<size=40%>x1000 RPM</size>\n<size=120%><b>{_currentRpmVal}</b></size>";
    }

    private void UpdateSportButtonStyle()
    {
        if (_sportModeButton == null) return;

        Image btnImage = _sportModeButton.GetComponent<Image>();
        if (btnImage != null)
        {
            btnImage.color = _isSportMode ? new Color(1f, 0.16f, 0.33f, 1f) : new Color(0f, 0.82f, 1f, 1f);
        }

        if (_buttonText != null)
        {
            _buttonText.text = _isSportMode ? "MODE: SPORT" : "MODE: ECO";
            _buttonText.color = Color.white;
        }
    }

    private void ConfigureText(TextMeshProUGUI tmp)
    {
        if (tmp == null) return;
        tmp.overflowMode = TextOverflowModes.Overflow;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
    }

    public void Show() 
    {
        gameObject.SetActive(true);
        if (_canvasGroup == null) _canvasGroup = GetComponent<CanvasGroup>();
        
        _canvasGroup.DOKill();
        transform.DOKill();

        transform.localScale = Vector3.one * 0.94f;
        transform.DOScale(1f, 0.35f).SetEase(Ease.OutBack);
        _canvasGroup.DOFade(1f, 0.35f).SetEase(Ease.OutCubic);
    }

    public void Hide() 
    {
        if (_canvasGroup == null) _canvasGroup = GetComponent<CanvasGroup>();
        if (!gameObject.activeInHierarchy) return;

        _canvasGroup.DOKill();
        transform.DOKill();

        transform.DOScale(0.95f, 0.25f).SetEase(Ease.InQuad);
        _canvasGroup.DOFade(0f, 0.25f).OnComplete(() => 
        {
            gameObject.SetActive(false);
        });
    }

    public void UpdateTelemetryText(int speed, int rpm, string gear)
    {
        _currentSpeedVal = speed;
        _currentRpmVal = rpm;

        string accentHex = _isSportMode ? "#FF2A54" : "#00D2FF";

        if (_speedText != null) 
            _speedText.text = $"{speed}\n<size=35%><color={accentHex}>KM/H</color></size>";

        RefreshCenterDisplay();

        if (_gearText != null) 
        {
            _gearText.text = $"{gear}\n<size=35%><color={accentHex}>GEAR</color></size>";

            if (_lastGear != gear && !string.IsNullOrEmpty(_lastGear))
            {
                _gearText.transform.DOKill();
                _gearText.transform.localScale = Vector3.one;
                _gearText.transform.DOPunchScale(Vector3.one * 0.22f, 0.25f, 6, 0.5f);
            }
            _lastGear = gear;
        }

        if (_rpmGauge != null)
        {
            float targetFill = Mathf.Clamp01(rpm / _maxRpm);
            
            _rpmGauge.DOKill();
            _rpmGauge.DOFillAmount(targetFill, 0.2f).SetEase(Ease.OutQuad);
            
            bool isRedline = rpm >= 6000;
            if (isRedline || _isSportMode)
            {
                _rpmGauge.color = new Color(1f, 0.16f, 0.33f) * 2.5f;
            }
            else
            {
                _rpmGauge.color = new Color(0f, 0.8f, 1f) * 2.5f;
            }

            if (_centerLabel != null)
            {
                _centerLabel.color = isRedline ? new Color(1f, 0.3f, 0.3f) : Color.white;

                if (isRedline)
                {
                    _centerLabel.rectTransform.DOKill(true);
                    _centerLabel.rectTransform.DOShakeAnchorPos(0.2f, 4f, 20, 90f, false, true);
                }
            }
        }
    }
}