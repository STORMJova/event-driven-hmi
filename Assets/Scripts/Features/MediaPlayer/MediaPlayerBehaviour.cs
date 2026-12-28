using System;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;

public class MediaPlayerBehaviour : BaseMonoBehaviour<IMediaPlayerFeatureInternal>
{
    [SerializeField] private TextMeshProUGUI _songTitleText;
    [SerializeField] private Button _playButton;
    [SerializeField] private Button _prevButton;
    [SerializeField] private Button _nextButton;
    [SerializeField] private Slider _progressBar;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private RectTransform _albumCoverRect;
    [SerializeField] private AudioClip[] _audioClips;

    public event Action<string> OnTrackChanged;
    public event Action<string, bool> OnPlayStateChanged;

    private readonly string[] _playlistTitles = new string[]
    {
        "Travis Scott - UTOPIA",
        "Travis Scott - FE!N",
        "Travis Scott - SICKO MODE"
    };

    private int _currentTrackIndex = 0;
    private bool _isPlaying = false;
    private TextMeshProUGUI _playButtonText;
    private readonly Color _playingColor = new Color(0f, 0.82f, 1f, 1f);

    protected override void ManagedAwake()
    {
        if (_canvasGroup == null) _canvasGroup = GetComponent<CanvasGroup>();
        if (_canvasGroup == null) _canvasGroup = gameObject.AddComponent<CanvasGroup>();

        if (_playButton != null)
        {
            _playButton.onClick.AddListener(OnPlayClicked);
            _playButtonText = _playButton.GetComponentInChildren<TextMeshProUGUI>();
        }

        if (_prevButton != null) _prevButton.onClick.AddListener(OnPrevClicked);
        if (_nextButton != null) _nextButton.onClick.AddListener(OnNextClicked);

        if (_progressBar != null)
        {
            _progressBar.minValue = 0f;
            _progressBar.maxValue = 100f;
            _progressBar.value = 0f;
            _progressBar.onValueChanged.AddListener(OnSliderScrubbed);
        }

        UpdateTrackUI();
        AnimateCoverState(false);
        Show();
    }

    public void Show()
    {
        if (_canvasGroup == null) _canvasGroup = GetComponent<CanvasGroup>();
        _canvasGroup.DOKill();
        transform.DOKill();
        transform.localScale = Vector3.one * 0.94f;
        transform.DOScale(1f, 0.35f).SetEase(Ease.OutBack);
        _canvasGroup.DOFade(1f, 0.3f);
        _canvasGroup.interactable = true;
        _canvasGroup.blocksRaycasts = true;
    }

    public void Hide()
    {
        if (_canvasGroup == null) _canvasGroup = GetComponent<CanvasGroup>();
        _canvasGroup.DOKill();
        transform.DOKill();
        transform.DOScale(0.95f, 0.2f).SetEase(Ease.InQuad);
        _canvasGroup.DOFade(0f, 0.2f);
        _canvasGroup.interactable = false;
        _canvasGroup.blocksRaycasts = false;
    }

    private void Update()
    {
        if (!_isPlaying || _progressBar == null) return;

        if (_audioSource != null && _audioSource.clip != null && _audioSource.clip.length > 0f)
        {
            if (_audioSource.isPlaying)
                _progressBar.SetValueWithoutNotify((_audioSource.time / _audioSource.clip.length) * 100f);
            else if (_progressBar.value >= 99f)
                OnNextClicked();
        }
        else
        {
            if (_progressBar.value < _progressBar.maxValue)
                _progressBar.SetValueWithoutNotify(_progressBar.value + Time.deltaTime * 5f);
            else
                OnNextClicked();
        }
    }

    private void OnPlayClicked()
    {
        PunchButton(_playButton);
        _isPlaying = !_isPlaying;

        if (_audioSource != null)
        {
            if (_isPlaying)
            {
                if (_audioSource.time > 0f) _audioSource.UnPause();
                else _audioSource.Play();
            }
            else
            {
                _audioSource.Pause();
            }
        }

        UpdateTrackUI();
        AnimateCoverState(_isPlaying);
    }

    private void OnPrevClicked()
    {
        PunchButton(_prevButton);
        if (_progressBar != null && _progressBar.value > 10f)
        {
            RestartCurrentTrack();
        }
        else
        {
            _currentTrackIndex = (_currentTrackIndex - 1 + _playlistTitles.Length) % _playlistTitles.Length;
            ChangeTrack();
        }
    }

    private void OnNextClicked()
    {
        PunchButton(_nextButton);
        _currentTrackIndex = (_currentTrackIndex + 1) % _playlistTitles.Length;
        ChangeTrack();
    }

    private void ChangeTrack()
    {
        _isPlaying = true;
        if (_progressBar != null) _progressBar.SetValueWithoutNotify(0f);

        if (_audioSource != null)
        {
            if (_audioClips != null && _audioClips.Length > _currentTrackIndex && _audioClips[_currentTrackIndex] != null)
                _audioSource.clip = _audioClips[_currentTrackIndex];

            _audioSource.Stop();
            _audioSource.time = 0f;
            _audioSource.Play();
        }

        if (_songTitleText != null)
        {
            _songTitleText.transform.DOKill();
            _songTitleText.transform.localScale = Vector3.one * 0.85f;
            _songTitleText.transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack);
        }

        UpdateTrackUI();
        AnimateCoverState(true, true);
        OnTrackChanged?.Invoke(_playlistTitles[_currentTrackIndex]);
    }

    private void RestartCurrentTrack()
    {
        if (_progressBar != null) _progressBar.SetValueWithoutNotify(0f);
        if (_audioSource != null)
        {
            _audioSource.time = 0f;
            if (_isPlaying) _audioSource.Play();
        }
        UpdateTrackUI();
    }

    private void OnSliderScrubbed(float newValue)
    {
        if (_audioSource != null && _audioSource.clip != null)
            _audioSource.time = (newValue / 100f) * _audioSource.clip.length;
    }

    private void UpdateTrackUI()
    {
        if (_songTitleText != null)
        {
            _songTitleText.text = _playlistTitles[_currentTrackIndex];
            _songTitleText.color = _isPlaying ? _playingColor : Color.white;
        }

        if (_playButtonText != null)
            _playButtonText.text = _isPlaying ? "PAUSA" : "PLAY";

        OnPlayStateChanged?.Invoke(_playlistTitles[_currentTrackIndex], _isPlaying);
    }

    private void AnimateCoverState(bool playing, bool trackChanged = false)
    {
        if (_albumCoverRect == null) return;
        _albumCoverRect.DOKill();

        if (trackChanged) _albumCoverRect.localScale = Vector3.one * 0.8f;

        if (playing)
        {
            _albumCoverRect.DOScale(1.03f, 0.35f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                _albumCoverRect.DOScale(1.07f, 0.7f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
            });
        }
        else
        {
            _albumCoverRect.DOScale(0.92f, 0.3f).SetEase(Ease.OutQuad);
        }
    }

    private void PunchButton(Button btn)
    {
        if (btn == null) return;
        btn.transform.DOKill();
        btn.transform.localScale = Vector3.one;
        btn.transform.DOPunchScale(Vector3.one * 0.12f, 0.2f, 6, 0.5f);
    }

    public void SetVolume(float newVolume)
    {
        if (_audioSource != null) _audioSource.volume = newVolume;
    }
}