using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;

/// <summary>
/// 直接解码 GPT-SoVITS 返回的 WAV，播放完毕后释放未交给调用方的音频。
/// </summary>
public class SoVITSTTSHandler : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;

    [Serializable]
    private class TTSPayload
    {
        public string text;
        public string text_lang;
        public string ref_audio_path;
        public string prompt_text;
        public string prompt_lang;
        public int top_k;
        public float top_p;
        public float temperature;
        public string text_split_method;
        public string media_type = "wav";
    }

    private Coroutine playback;
    private UnityWebRequest request;
    private AudioClip ownedClip;

    public bool IsPlaying => playback != null;

    void Awake()
    {
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
    }

    void OnDisable() => Stop();

    public void Speak(string text, Action<AudioClip> onClipReady = null, Action onComplete = null)
    {
        Stop();
        var data = SaveLoadHandler.Instance?.data;
        if (!isActiveAndEnabled || data == null || !data.ttsEnabled || string.IsNullOrWhiteSpace(text) ||
            !Uri.TryCreate(data.ttsApiUrl, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            onComplete?.Invoke();
            return;
        }
        playback = StartCoroutine(Play(null, text, onClipReady, onComplete));
    }

    public void PlayClip(AudioClip clip, Action onComplete = null)
    {
        Stop();
        if (!isActiveAndEnabled || !clip)
        {
            onComplete?.Invoke();
            return;
        }
        playback = StartCoroutine(Play(clip, null, null, onComplete));
    }

    public void Stop()
    {
        if (playback == null) return;
        var running = playback;
        playback = null;
        StopCoroutine(running);
        ReleasePlayback();
    }

    private void ReleasePlayback()
    {
        if (request != null)
        {
            if (!request.isDone) request.Abort();
            request.Dispose();
            request = null;
        }
        if (audioSource)
        {
            audioSource.Stop();
            audioSource.clip = null;
        }
        if (ownedClip) Destroy(ownedClip);
        ownedClip = null;
    }

    private IEnumerator Play(AudioClip clip, string text, Action<AudioClip> onClipReady, Action onComplete)
    {
        // 确保同步异常或立即结束时，StartCoroutine 的返回值不会覆盖清理后的状态。
        yield return null;
        var running = playback;
        try
        {
            if (!clip && text != null)
            {
                request = CreateRequest(text);
                yield return request.SendWebRequest();
                if (request.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogWarning($"语音合成失败，状态码 {request.responseCode}");
                    yield break;
                }
                clip = ownedClip = DownloadHandlerAudioClip.GetContent(request);
            }
            if (!clip || clip.length <= 0 || !audioSource || !audioSource.isActiveAndEnabled) yield break;
            if (onClipReady != null)
            {
                // 回调接管音频的生命周期，支持之后调用 PlayClip 重播。
                ownedClip = null;
                onClipReady(clip);
                if (playback != running) yield break;
            }
            if (text != null) audioSource.volume = SaveLoadHandler.Instance?.data.ttsVolume ?? 1f;
            audioSource.clip = clip;
            audioSource.loop = false;
            audioSource.Play();
            while (audioSource && audioSource.isPlaying && audioSource.clip == clip) yield return null;
        }
        finally
        {
            if (playback == running)
            {
                playback = null;
                ReleasePlayback();
                onComplete?.Invoke();
            }
        }
    }

    private UnityWebRequest CreateRequest(string text)
    {
        var data = SaveLoadHandler.Instance.data;
        var payload = new TTSPayload
        {
            text = text,
            text_lang = data.ttsTextLang,
            ref_audio_path = data.ttsRefAudioPath,
            prompt_text = data.ttsPromptText,
            prompt_lang = data.ttsPromptLang,
            top_k = data.ttsTopK,
            top_p = data.ttsTopP,
            temperature = data.ttsTemperature,
            text_split_method = data.ttsTextSplitMethod,
            media_type = "wav"
        };

        string jsonBody = JsonConvert.SerializeObject(payload);
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonBody);

        var req = new UnityWebRequest(data.ttsApiUrl, "POST");
        req.uploadHandler = new UploadHandlerRaw(bodyRaw);
        req.downloadHandler = new DownloadHandlerAudioClip(data.ttsApiUrl, AudioType.WAV);
        req.SetRequestHeader("content-type", "application/json");
        req.timeout = 120;
        return req;
    }
}
