using System.IO;
using System.Threading;
using CCE.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class HitsoundCalibrationSceneController : MonoBehaviour
{
    private IAudioManager _audioManager;
    private bool _playHitsound = false;
    private int _lastHitsound = 0;
    private Thread _thread;
    private int _offset = 0;
    [SerializeField] private TMP_InputField _offsetText;

    void Start()
    {
        _offsetText.onEndEdit.AddListener(RefreshOffset);
        _audioManager = AudioManagerProvider.AudioManager;
        string audioPath = Path.Combine(Application.streamingAssetsPath, "30bpm.mp3");
        UnityWebRequest unityWebRequest = UnityWebRequest.Get(audioPath);
        unityWebRequest.SendWebRequest();
        while (!unityWebRequest.isDone) ;
        byte[] audioFileBytes = unityWebRequest.downloadHandler.data;
        IAudioStream stream = _audioManager.CreateStream(audioFileBytes, AudioStreamType.ForPlayback);
        _audioManager.LoadAudio(stream, true);
        _audioManager.SetHitsoundVolume(0.02f);
        _audioManager.Play();

        _thread = new Thread(new ThreadStart(ThreadFunc));
        _thread.Start();
    }

    public void ToggleHitsound(bool value)
    {
        _playHitsound = value;
    }

    private void RefreshOffset(string offset)
    {
        _offset = int.Parse(offset);
    }

    private void RefreshOffsetText()
    {
        _offsetText.SetTextWithoutNotify(_offset.ToString());
    }

    public void IncrementOffset()
    {
        _offset += 10;
        RefreshOffsetText();
    }

    public void DecrementOffset()
    {
        _offset -= 10;
        RefreshOffsetText();
    }

    void OnApplicationQuit()
    {
        _thread.Abort();
    }

    void ThreadFunc()
    {
        while (true)
        {
            double audioTime = _audioManager.Time;
            if (audioTime + _offset / 1000.0 >= _lastHitsound)
            {
                if (_playHitsound)
                {
                    _audioManager.PlayHitsound();
                }
                _lastHitsound += 2;
            }
        }
    }
}
