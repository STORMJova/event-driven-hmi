using UnityEngine;
using TMPro;
using DG.Tweening; 

public class ToastBehaviour : BaseMonoBehaviour<IToastFeatureInternal>
{
    [Header("Componenti Grafici")]
    public TextMeshProUGUI testoToast;
    public CanvasGroup canvasGroup;

    protected override void ManagedAwake()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
        }
        gameObject.SetActive(false);
    }

    public void MostraMessaggio(string messaggio, float durata = 2.5f)
    {
        gameObject.SetActive(true);
        
        if (testoToast != null)
        {
            testoToast.text = messaggio;
        }

        if (canvasGroup != null)
        {
            canvasGroup.DOKill(); 

            Sequence seq = DOTween.Sequence();
            seq.Append(canvasGroup.DOFade(1f, 0.3f).SetEase(Ease.OutCubic));
            seq.AppendInterval(durata);
            seq.Append(canvasGroup.DOFade(0f, 0.3f).SetEase(Ease.InCubic));
            seq.OnComplete(() => 
            {
                gameObject.SetActive(false);
            });
        }
    }
}