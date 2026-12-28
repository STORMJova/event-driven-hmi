using System.Threading.Tasks;
using UnityEngine;

public class MediaPlayerFeature : BaseFeature, IMediaPlayerFeature, IMediaPlayerFeatureInternal
{
    private MediaPlayerBehaviour _view; 

    public MediaPlayerFeature(Client client) : base(client) { }

    public async Task InstantiateMediaPlayerFeature()
    {
        ResourceRequest request = Resources.LoadAsync<GameObject>("MediaPlayerView");
        while (!request.isDone) await Task.Yield();

        GameObject prefab = request.asset as GameObject;
        GameObject instance = Object.Instantiate(prefab);
        
        Canvas mainCanvas = Object.FindAnyObjectByType<Canvas>();
        instance.transform.SetParent(mainCanvas.transform, false);

        _view = instance.GetComponent<MediaPlayerBehaviour>();
        if (_view != null)
        {
            _view.Initialize(this);
            _view.OnTrackChanged += HandleTrackChanged;
            _view.OnPlayStateChanged += HandlePlayStateChanged;
        }

        var broadcaster = _client.Services.Get<IBroadcaster>();
        broadcaster.Add<ChangeAppEvent>(OnChangeApp);
        broadcaster.Add<VolumeChangeEvent>(OnVolumeChanged);
    }

    private void HandleTrackChanged(string trackName)
    {
        var broadcaster = _client.Services.Get<IBroadcaster>();
        broadcaster.Broadcast(new ShowToastEvent($"In riproduzione: {trackName}", 2f));
    }

    private void HandlePlayStateChanged(string trackName, bool isPlaying)
    {
        var broadcaster = _client.Services.Get<IBroadcaster>();
        broadcaster.Broadcast(new TrackChangeEvent { TrackTitle = trackName, IsPlaying = isPlaying });
    }

    private void OnChangeApp(ChangeAppEvent evt)
    {
        if (_view == null) return;

        if (evt.TargetApp == AppType.Musica) _view.Show();
        else _view.Hide();
    }

    private void OnVolumeChanged(VolumeChangeEvent evt)
    {
        if (_view != null) _view.SetVolume(evt.Volume);
    }

    public Client GetClient() => _client;
}