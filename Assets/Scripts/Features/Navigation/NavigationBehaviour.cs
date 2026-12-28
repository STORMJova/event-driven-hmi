using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using DG.Tweening;

public class NavigationBehaviour : BaseMonoBehaviour<INavigationFeatureInternal>, IScrollHandler, IDragHandler, IPointerClickHandler
{
    public event Action OnRecalculateRequested;

    private CanvasGroup _canvasGroup;
    private RectTransform _mapFrame;
    private RectTransform _mapContent;
    private TextMeshProUGUI _statusBadgeText;

    private float _currentZoom = 1f;
    private const float MinZoom = 1f;
    private const float MaxZoom = 2.5f;

    protected override void ManagedAwake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        if (_canvasGroup == null) _canvasGroup = gameObject.AddComponent<CanvasGroup>();

        SetupMaskableMap();
        CreateLiveNavigationHUD();
    }

    private void SetupMaskableMap()
    {
        Graphic targetGraphic = null;

        foreach (var raw in GetComponentsInChildren<RawImage>(true))
        {
            if (raw.texture != null) { targetGraphic = raw; break; }
        }

        if (targetGraphic == null)
        {
            foreach (var img in GetComponentsInChildren<Image>(true))
            {
                if (img.sprite != null) { targetGraphic = img; break; }
            }
        }

        if (targetGraphic != null)
        {
            RectTransform targetRect = targetGraphic.rectTransform;
            targetGraphic.raycastTarget = true;

            if (targetRect != transform)
            {
                GameObject maskObj = new GameObject("MapMaskFrame");
                maskObj.transform.SetParent(targetRect.parent, false);
                maskObj.transform.SetSiblingIndex(targetRect.GetSiblingIndex());

                _mapFrame = maskObj.AddComponent<RectTransform>();
                CopyRectTransform(targetRect, _mapFrame);
                maskObj.AddComponent<RectMask2D>();

                targetRect.SetParent(_mapFrame, false);
                targetRect.anchorMin = Vector2.zero;
                targetRect.anchorMax = Vector2.one;
                targetRect.pivot = new Vector2(0.5f, 0.5f);
                targetRect.sizeDelta = Vector2.zero;
                targetRect.anchoredPosition = Vector2.zero;

                _mapContent = targetRect;
            }
            else
            {
                _mapFrame = targetRect;
                if (_mapFrame.GetComponent<RectMask2D>() == null)
                    _mapFrame.gameObject.AddComponent<RectMask2D>();

                GameObject childObj = new GameObject("InteractiveMapContent");
                childObj.transform.SetParent(_mapFrame, false);
                childObj.transform.SetAsFirstSibling();

                _mapContent = childObj.AddComponent<RectTransform>();
                _mapContent.anchorMin = Vector2.zero;
                _mapContent.anchorMax = Vector2.one;
                _mapContent.pivot = new Vector2(0.5f, 0.5f);
                _mapContent.sizeDelta = Vector2.zero;
                _mapContent.anchoredPosition = Vector2.zero;

                if (targetGraphic is Image rootImg)
                {
                    Image childImg = childObj.AddComponent<Image>();
                    childImg.sprite = rootImg.sprite;
                    childImg.preserveAspect = rootImg.preserveAspect;
                    childImg.raycastTarget = true;
                    rootImg.sprite = null;
                    rootImg.color = new Color(0.04f, 0.06f, 0.09f, 1f);
                }
                else if (targetGraphic is RawImage rootRaw)
                {
                    RawImage childRaw = childObj.AddComponent<RawImage>();
                    childRaw.texture = rootRaw.texture;
                    childRaw.uvRect = rootRaw.uvRect;
                    childRaw.raycastTarget = true;
                    rootRaw.texture = null;
                    rootRaw.color = new Color(0.04f, 0.06f, 0.09f, 1f);
                }
            }
        }
    }

    private void CopyRectTransform(RectTransform source, RectTransform dest)
    {
        dest.anchorMin = source.anchorMin;
        dest.anchorMax = source.anchorMax;
        dest.pivot = source.pivot;
        dest.anchoredPosition = source.anchoredPosition;
        dest.sizeDelta = source.sizeDelta;
        dest.localScale = source.localScale;
    }

    private void CreateLiveNavigationHUD()
    {
        Transform parentTarget = _mapFrame != null ? _mapFrame : transform;

        GameObject hudBar = new GameObject("LiveTrafficHUD");
        hudBar.transform.SetParent(parentTarget, false);

        RectTransform hudRect = hudBar.AddComponent<RectTransform>();
        hudRect.anchorMin = new Vector2(0.5f, 0f);
        hudRect.anchorMax = new Vector2(0.5f, 0f);
        hudRect.pivot = new Vector2(0.5f, 0f);
        hudRect.anchoredPosition = new Vector2(0f, 18f);
        hudRect.sizeDelta = new Vector2(680f, 66f);

        Image hudBg = hudBar.AddComponent<Image>();
        hudBg.color = new Color(0.07f, 0.09f, 0.13f, 0.96f);

        CreateHudButton(hudBar.transform, "ZoomOutBtn", "-", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(38f, 0f), new Vector2(70f, -10f), () => ChangeZoomByButton(-0.3f));

        CreateHudButton(hudBar.transform, "ZoomInBtn", "+", new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-38f, 0f), new Vector2(70f, -10f), () => ChangeZoomByButton(0.3f));

        GameObject centerBtnObj = new GameObject("RecalculateBtn");
        centerBtnObj.transform.SetParent(hudBar.transform, false);

        RectTransform centerRect = centerBtnObj.AddComponent<RectTransform>();
        centerRect.anchorMin = Vector2.zero;
        centerRect.anchorMax = Vector2.one;
        centerRect.offsetMin = new Vector2(80f, 0f);
        centerRect.offsetMax = new Vector2(-80f, 0f);

        Image centerBg = centerBtnObj.AddComponent<Image>();
        centerBg.color = new Color(0f, 0f, 0f, 0.01f);

        Button recalcBtn = centerBtnObj.AddComponent<Button>();
        recalcBtn.onClick.AddListener(() =>
        {
            hudRect.DOKill();
            hudRect.localScale = Vector3.one;
            hudRect.DOPunchScale(Vector3.one * 0.06f, 0.25f, 6, 0.5f);
            AnimateMapRecalculate();
            OnRecalculateRequested?.Invoke();
        });

        _statusBadgeText = centerBtnObj.AddComponent<TextMeshProUGUI>();
        if (_statusBadgeText == null)
        {
            GameObject txtChild = new GameObject("StatusText");
            txtChild.transform.SetParent(centerBtnObj.transform, false);
            RectTransform tr = txtChild.AddComponent<RectTransform>();
            tr.anchorMin = Vector2.zero;
            tr.anchorMax = Vector2.one;
            tr.sizeDelta = Vector2.zero;
            _statusBadgeText = txtChild.AddComponent<TextMeshProUGUI>();
        }

        _statusBadgeText.alignment = TextAlignmentOptions.Center;
        _statusBadgeText.fontSize = 23f;
        _statusBadgeText.color = Color.white;
        _statusBadgeText.text = "<b><color=#00D2FF>● LIVE E45</color></b>  |  34 min (41 km)  <color=#00D2FF>[RICALCOLA]</color>";
    }

    private void CreateHudButton(Transform parent, string name, string symbol, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta, Action onClick)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);

        RectTransform rect = btnObj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = sizeDelta;

        Image img = btnObj.AddComponent<Image>();
        img.color = new Color(0.15f, 0.19f, 0.26f, 1f);

        Button btn = btnObj.AddComponent<Button>();
        btn.onClick.AddListener(() =>
        {
            rect.DOKill();
            rect.localScale = Vector3.one;
            rect.DOPunchScale(Vector3.one * 0.15f, 0.2f, 5, 0.5f);
            onClick?.Invoke();
        });

        GameObject txtObj = new GameObject("Label");
        txtObj.transform.SetParent(btnObj.transform, false);
        RectTransform txtRect = txtObj.AddComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.sizeDelta = Vector2.zero;

        TextMeshProUGUI tmp = txtObj.AddComponent<TextMeshProUGUI>();
        tmp.text = $"<b>{symbol}</b>";
        tmp.fontSize = 30f;
        tmp.color = new Color(0f, 0.82f, 1f, 1f);
        tmp.alignment = TextAlignmentOptions.Center;
    }

    private void ChangeZoomByButton(float delta)
    {
        if (_mapContent == null) return;

        _currentZoom = Mathf.Clamp(_currentZoom + delta, MinZoom, MaxZoom);
        _mapContent.DOKill();
        _mapContent.DOScale(_currentZoom, 0.25f).SetEase(Ease.OutBack);

        if (_currentZoom <= 1.01f)
            _mapContent.DOAnchorPos(Vector2.zero, 0.25f).SetEase(Ease.OutCubic);
        else
            ClampMapPosition();
    }

    public void UpdateRouteStatus(bool isOnline, bool isSportMode)
    {
        if (_statusBadgeText == null) return;

        if (!isOnline)
        {
            _statusBadgeText.text = "<b><color=#FF4444>● OFFLINE</color></b>  |  Mappa Cache E45";
            return;
        }

        if (isSportMode)
        {
            _statusBadgeText.text = "<b><color=#FF2A54>● SPORT E45</color></b>  |  26 min (41 km)  <color=#FF2A54>[VELOCE]</color>";
        }
        else
        {
            _statusBadgeText.text = "<b><color=#00D2FF>● LIVE E45</color></b>  |  34 min (41 km)  <color=#00D2FF>[RICALCOLA]</color>";
        }
    }

    private void AnimateMapRecalculate()
    {
        if (_mapContent == null) return;

        _mapContent.DOKill();
        _currentZoom = 1.35f;
        _mapContent.DOScale(_currentZoom, 0.3f).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            _currentZoom = 1f;
            _mapContent.DOScale(1f, 0.45f).SetEase(Ease.InOutCubic);
            _mapContent.DOAnchorPos(Vector2.zero, 0.45f).SetEase(Ease.InOutCubic);
        });
    }

    public void OnScroll(PointerEventData eventData)
    {
        if (_mapContent == null) return;

        float zoomDelta = eventData.scrollDelta.y * 0.15f;
        _currentZoom = Mathf.Clamp(_currentZoom + zoomDelta, MinZoom, MaxZoom);

        _mapContent.DOKill();
        _mapContent.DOScale(_currentZoom, 0.2f).SetEase(Ease.OutQuad);

        if (_currentZoom <= 1.01f)
            _mapContent.DOAnchorPos(Vector2.zero, 0.2f);
        else
            ClampMapPosition();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (_mapContent == null) return;

        if (_currentZoom <= 1.02f)
        {
            _currentZoom = 1.25f;
            _mapContent.DOScale(_currentZoom, 0.2f).SetEase(Ease.OutQuad);
        }

        _mapContent.anchoredPosition += eventData.delta;
        ClampMapPosition();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.clickCount == 2 && _mapContent != null)
        {
            _currentZoom = (_currentZoom > 1.1f) ? 1f : 1.65f;
            _mapContent.DOKill();
            _mapContent.DOScale(_currentZoom, 0.35f).SetEase(Ease.OutBack);
            _mapContent.DOAnchorPos(Vector2.zero, 0.35f).SetEase(Ease.OutCubic);
        }
    }

    private void ClampMapPosition()
    {
        if (_mapFrame == null || _mapContent == null) return;

        float maxOffsetX = (_mapFrame.rect.width * (_currentZoom - 1f)) * 0.5f;
        float maxOffsetY = (_mapFrame.rect.height * (_currentZoom - 1f)) * 0.5f;

        Vector2 pos = _mapContent.anchoredPosition;
        pos.x = Mathf.Clamp(pos.x, -maxOffsetX, maxOffsetX);
        pos.y = Mathf.Clamp(pos.y, -maxOffsetY, maxOffsetY);
        _mapContent.anchoredPosition = pos;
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
        if (!gameObject.activeInHierarchy) return;
        if (_canvasGroup == null) _canvasGroup = GetComponent<CanvasGroup>();

        _canvasGroup.DOKill();
        transform.DOKill();

        transform.DOScale(0.95f, 0.25f).SetEase(Ease.InQuad);
        _canvasGroup.DOFade(0f, 0.25f).OnComplete(() => gameObject.SetActive(false));
    }
}