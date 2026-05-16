using System.IO;
using CCE.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class VisualsCalibrationSceneController : MonoBehaviour
{
    private IAudioManager _audioManager;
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

    public void Update()
    {

    }
}
