using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class ReorderableAppButton : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Transform _parentContainer;
    private CanvasGroup _canvasGroup;
    private HorizontalLayoutGroup _layoutGroup;

    private Vector3 _startButtonLocalPos;
    private Vector2 _startMouseLocalPos;

    void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        if (_canvasGroup == null) _canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _parentContainer = transform.parent;
        _layoutGroup = _parentContainer.GetComponent<HorizontalLayoutGroup>();

        if (_layoutGroup != null) _layoutGroup.enabled = false;

        _startButtonLocalPos = transform.localPosition;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _parentContainer as RectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out _startMouseLocalPos
        );

        _canvasGroup.alpha = 0.8f;
        _canvasGroup.blocksRaycasts = false;
        transform.DOScale(1.1f, 0.15f);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (_parentContainer == null) return;

        Vector2 currentMouseLocalPos;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _parentContainer as RectTransform,
            eventData.position,
            eventData.pressEventCamera,
            out currentMouseLocalPos))
        {
            return;
        }

        float deltaX = currentMouseLocalPos.x - _startMouseLocalPos.x;
        float newX = _startButtonLocalPos.x + deltaX;

        RectTransform parentRect = _parentContainer as RectTransform;
        if (parentRect != null)
        {
            float halfWidth = (parentRect.rect.width * 0.5f) - 60f;
            newX = Mathf.Clamp(newX, -halfWidth, halfWidth);
        }

        transform.localPosition = new Vector3(newX, _startButtonLocalPos.y, _startButtonLocalPos.z);

        float mouseX = eventData.position.x;
        for (int i = 0; i < _parentContainer.childCount; i++)
        {
            Transform sibling = _parentContainer.GetChild(i);
            if (sibling == transform || !sibling.gameObject.activeInHierarchy) continue;

            float siblingX = RectTransformUtility.WorldToScreenPoint(eventData.pressEventCamera, sibling.position).x;

            if (Mathf.Abs(mouseX - siblingX) < 55f)
            {
                int siblingIndex = sibling.GetSiblingIndex();
                if (transform.GetSiblingIndex() != siblingIndex)
                {
                    transform.SetSiblingIndex(siblingIndex);

                    if (_layoutGroup != null)
                    {
                        _layoutGroup.enabled = true;
                        LayoutRebuilder.ForceRebuildLayoutImmediate(parentRect);
                        _layoutGroup.enabled = false;
                        transform.localPosition = new Vector3(newX, _startButtonLocalPos.y, _startButtonLocalPos.z);
                    }
                }
                break;
            }
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _canvasGroup.alpha = 1f;
        _canvasGroup.blocksRaycasts = true;
        transform.DOScale(1f, 0.15f);

        if (_layoutGroup != null)
        {
            _layoutGroup.enabled = true;
            LayoutRebuilder.ForceRebuildLayoutImmediate(_parentContainer as RectTransform);
        }
    }
}