using System.Threading.Tasks;
using UnityEngine;

public class ToastFeature : BaseFeature, IToastFeature, IToastFeatureInternal
{
    private ToastBehaviour _behaviour;

    public ToastFeature(Client client) : base(client) { }

    public async Task InstantiateToastFeature()
    {
        ResourceRequest request = Resources.LoadAsync<GameObject>("ToastView");

        while (!request.isDone)
        {
            await Task.Yield();
        }

        GameObject prefab = request.asset as GameObject;
        if (prefab == null)
        {
            Debug.LogError("Impossibile trovare 'ToastView' nella cartella Resources!");
            return;
        }

        GameObject instance = Object.Instantiate(prefab);
        Canvas mainCanvas = Object.FindAnyObjectByType<Canvas>();
        instance.transform.SetParent(mainCanvas.transform, false);
        
        instance.transform.SetAsLastSibling();

        _behaviour = instance.GetComponent<ToastBehaviour>();
        if (_behaviour != null)
        {
            _behaviour.Initialize(this);
        }

        var broadcaster = _client.Services.Get<IBroadcaster>();
        
        broadcaster.Add<ShowToastEvent>(OnShowToastRequested);
        broadcaster.Add<ChangeAppEvent>(OnAppChanged);
    }

    private void OnShowToastRequested(ShowToastEvent evt)
    {
        ShowToast(evt.Message, evt.Duration > 0 ? evt.Duration : 2.5f);
    }

    private void OnAppChanged(ChangeAppEvent evt)
    {
        ShowToast($"Passaggio a: {evt.TargetApp}", 2.0f);
    }

    public void ShowToast(string message, float duration = 2.5f)
    {
        if (_behaviour != null)
        {
            _behaviour.transform.SetAsLastSibling();
            _behaviour.MostraMessaggio(message, duration);
        }
    }

    public Client GetClient() => _client;
}