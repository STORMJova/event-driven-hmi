using System.Threading.Tasks;
using UnityEngine;

public class MenuFeature : BaseFeature, IMenuFeature, IMenuFeatureInternal
{
    public MenuFeature(Client client) : base(client) { }

    public async Task InstantiateMenuFeature() 
    {
        ResourceRequest request = Resources.LoadAsync<GameObject>("MenuView");
        
        while (!request.isDone)
        {
            await Task.Yield(); 
        }

        GameObject prefab = request.asset as GameObject;
        if (prefab == null)
        {
            Debug.LogError("Impossibile trovare 'MenuView' nella cartella Resources!");
            return;
        }

        GameObject instance = Object.Instantiate(prefab);
        Canvas mainCanvas = Object.FindAnyObjectByType<Canvas>();
        instance.transform.SetParent(mainCanvas.transform, false);
        instance.transform.SetAsLastSibling();

        var behaviour = instance.GetComponent<MenuBehaviour>();
        if (behaviour != null)
        {
            behaviour.Initialize(this);
        }

        behaviour.OnAppRequested += (appType) => 
            {
                Debug.Log($"[MENU] Richiesta apertura app: {appType}");
                _client.Services.Get<IBroadcaster>().Broadcast(new ChangeAppEvent { TargetApp = appType });
            };
    }

    public Client GetClient() => _client;
}