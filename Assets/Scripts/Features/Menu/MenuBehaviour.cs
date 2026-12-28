using UnityEngine;
using UnityEngine.UI;
using System;
using DG.Tweening;

public class MenuBehaviour : BaseMonoBehaviour<IMenuFeatureInternal>
{
    [Header("Bottoni Barra Inferiore (Dock)")]
    [SerializeField] private Button _musicButton;
    [SerializeField] private Button _navButton; 
    [SerializeField] private Button _telemetryButton;
    [SerializeField] private Button _settingsButton;

    [Header("Schermata Home Principale (Opzionale)")]
    [SerializeField] private GameObject _homeScreenPanel;
    [SerializeField] private Button _homeToggleButton;
    [SerializeField] private Button _homeMusicCard;
    [SerializeField] private Button _homeNavCard;
    [SerializeField] private Button _homeTelemetryCard;
    [SerializeField] private Button _homeSettingsCard;

    public event Action<AppType> OnAppRequested;

    private readonly Color _activeAppColor = new Color(0f, 0.82f, 1f, 1f);    
    private readonly Color _inactiveAppColor = new Color(0.15f, 0.18f, 0.24f, 1f); 

    protected override void ManagedAwake()
    {
        if (_musicButton != null)
            _musicButton.onClick.AddListener(() => SelectApp(AppType.Musica, _musicButton));

        if (_navButton != null)
            _navButton.onClick.AddListener(() => SelectApp(AppType.Navigatore, _navButton));

        if (_telemetryButton != null)
            _telemetryButton.onClick.AddListener(() => SelectApp(AppType.Telemetria, _telemetryButton));

        if (_settingsButton != null)
            _settingsButton.onClick.AddListener(() => SelectApp(AppType.Impostazioni, _settingsButton));

        if (_homeMusicCard != null)
            _homeMusicCard.onClick.AddListener(() => SelectApp(AppType.Musica, _musicButton));

        if (_homeNavCard != null)
            _homeNavCard.onClick.AddListener(() => SelectApp(AppType.Navigatore, _navButton));

        if (_homeTelemetryCard != null)
            _homeTelemetryCard.onClick.AddListener(() => SelectApp(AppType.Telemetria, _telemetryButton));

        if (_homeSettingsCard != null)
            _homeSettingsCard.onClick.AddListener(() => SelectApp(AppType.Impostazioni, _settingsButton));

        if (_homeToggleButton != null)
            _homeToggleButton.onClick.AddListener(ShowHomeScreen);

        HighlightActiveButton(AppType.Musica);

        PlayBootAnimation();
    }

    private void PlayBootAnimation()
    {
        CanvasGroup cg = GetComponent<CanvasGroup>();
        if (cg == null) cg = gameObject.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
        cg.DOFade(1f, 0.45f).SetEase(Ease.OutCubic);

        RectTransform rect = transform as RectTransform;
        if (rect != null)
        {
            Vector2 targetPos = rect.anchoredPosition;
            rect.anchoredPosition = new Vector2(targetPos.x, targetPos.y - 80f);
            rect.DOAnchorPos(targetPos, 0.5f).SetEase(Ease.OutBack);
        }

        Button[] dockButtons = { _musicButton, _navButton, _telemetryButton, _settingsButton };
        for (int i = 0; i < dockButtons.Length; i++)
        {
            if (dockButtons[i] != null)
            {
                Transform btnTransform = dockButtons[i].transform;
                btnTransform.localScale = Vector3.zero;
                btnTransform.DOScale(1f, 0.35f)
                    .SetDelay(0.12f + (i * 0.07f))
                    .SetEase(Ease.OutBack);
            }
        }
    }

    private void SelectApp(AppType appType, Button clickedButton = null)
    {
        if (_homeScreenPanel != null)
        {
            _homeScreenPanel.SetActive(false);
        }

        if (clickedButton != null)
        {
            clickedButton.transform.DOKill();
            clickedButton.transform.localScale = Vector3.one;
            clickedButton.transform.DOPunchScale(Vector3.one * 0.12f, 0.22f, 6, 0.5f);
        }

        HighlightActiveButton(appType);
        OnAppRequested?.Invoke(appType);
    }

    public void ShowHomeScreen()
    {
        if (_homeScreenPanel != null)
        {
            _homeScreenPanel.SetActive(true);
            transform.SetAsLastSibling();
        }
    }

    private void HighlightActiveButton(AppType activeApp)
    {
        SetButtonColor(_musicButton, activeApp == AppType.Musica);
        SetButtonColor(_navButton, activeApp == AppType.Navigatore);
        SetButtonColor(_telemetryButton, activeApp == AppType.Telemetria);
        SetButtonColor(_settingsButton, activeApp == AppType.Impostazioni);
    }

    private void SetButtonColor(Button btn, bool isActive)
    {
        if (btn != null && btn.targetGraphic != null)
        {
            btn.targetGraphic.color = isActive ? _activeAppColor : _inactiveAppColor;
        }
    }
}