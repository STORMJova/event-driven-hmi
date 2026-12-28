using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using DG.Tweening;

public class SideBarBehaviour : BaseMonoBehaviour<ISideBarFeatureInternal>
{
    [Header("Interfaccia Grafica")]
    public TextMeshProUGUI testoOra;
    public TextMeshProUGUI testoConnessione;

    public event Action OnConnectionClicked;

    private ConnectivityService _servizioConnessione;
    private string _baseConnectionText = "<color=#FFFFFF>4G</color>";
    private string _currentTrackShort = "In Pausa";
    private bool _isPlaying = false;
    private bool _isSportMode = false;

    protected override void ManagedAwake()
    {
        _servizioConnessione = FindAnyObjectByType<ConnectivityService>();

        if (testoConnessione != null)
        {
            testoConnessione.overflowMode = TextOverflowModes.Overflow;
            testoConnessione.alignment = TextAlignmentOptions.Top;
            testoConnessione.raycastTarget = true;

            Button connBtn = testoConnessione.GetComponent<Button>();
            if (connBtn == null) connBtn = testoConnessione.gameObject.AddComponent<Button>();
            connBtn.transition = Selectable.Transition.None;
            connBtn.onClick.AddListener(() => OnConnectionClicked?.Invoke());

            bool online = _servizioConnessione == null || _servizioConnessione.isConnected();
            SetConnectionVisuals(online, false);
        }

        CanvasGroup cg = GetComponent<CanvasGroup>();
        if (cg == null) cg = gameObject.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
        cg.DOFade(1f, 0.45f).SetEase(Ease.OutCubic);

        RectTransform rect = transform as RectTransform;
        if (rect != null)
        {
            Vector2 targetPos = rect.anchoredPosition;
            rect.anchoredPosition = new Vector2(targetPos.x - 120f, targetPos.y);
            rect.DOAnchorPos(targetPos, 0.5f).SetEase(Ease.OutCubic);
        }
    }

    private void Update()
    {
        if (testoOra != null)
        {
            testoOra.text = DateTime.Now.ToString("HH:mm");
        }
    }

    public void SetConnectionVisuals(bool isOnline, bool animate = true)
    {
        _baseConnectionText = isOnline
            ? "<color=#FFFFFF>4G</color>"
            : "<color=#FF4444><b>Offline</b></color>";

        RefreshSideBarText();
        if (animate) AnimateWidgetUpdate();
    }

    public void UpdateMusicWidget(string fullTrackTitle, bool isPlaying)
    {
        _isPlaying = isPlaying;

        if (!string.IsNullOrEmpty(fullTrackTitle) && fullTrackTitle.Contains("-"))
        {
            string[] parts = fullTrackTitle.Split('-');
            _currentTrackShort = parts[parts.Length - 1].Trim();
        }
        else
        {
            _currentTrackShort = fullTrackTitle;
        }

        RefreshSideBarText();
        AnimateWidgetUpdate();
    }

    public void UpdateDriveModeWidget(bool isSport)
    {
        _isSportMode = isSport;
        RefreshSideBarText();
        AnimateWidgetUpdate();
    }

    private void RefreshSideBarText()
    {
        if (testoConnessione == null) return;

        string modeBadge = _isSportMode
            ? "<size=65%><color=#FF2A54><b>[SPORT]</b></color></size>"
            : "<size=65%><color=#00D2FF>[ECO]</color></size>";

        string musicBadge = _isPlaying
            ? $"<size=58%><color=#00D2FF>ON AIR</color>\n<color=#FFFFFF>{_currentTrackShort}</color></size>"
            : "<size=55%><color=#8892B0>Audio\nPausa</color></size>";

        testoConnessione.text = $"{_baseConnectionText}\n\n{modeBadge}\n\n{musicBadge}";
    }

    private void AnimateWidgetUpdate()
    {
        if (testoConnessione == null) return;
        testoConnessione.transform.DOKill();
        testoConnessione.transform.localScale = Vector3.one;
        testoConnessione.transform.DOPunchScale(Vector3.one * 0.12f, 0.25f, 6, 0.5f);
    }
}