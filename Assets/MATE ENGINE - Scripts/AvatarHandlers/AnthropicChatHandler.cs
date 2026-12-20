using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;

/// <summary>
/// Anthropic API chat handler. Drop-in replacement for LLMCharacter in ChatBot.cs.
/// Mirrors the request format from cli_agent.py exactly.
/// </summary>
public class AnthropicChatHandler : MonoBehaviour
{
    [Serializable]
    private class Message
    {
        public string role;
        public string content;
    }

    [Serializable]
    private class RequestPayload
    {
        public string model;
        public int max_tokens;
        public string system;
        public List<Message> messages;
    }

#pragma warning disable CS0649 // fields populated via Newtonsoft.Json
    [Serializable]
    private class ContentBlock
    {
        public string type;
        public string text;
    }

    [Serializable]
    private class ResponsePayload
    {
        public List<ContentBlock> content;
    }
#pragma warning restore CS0649

    private List<Message> history = new List<Message>();
    private UnityWebRequest activeRequest;
    private Action finishRequest;

    // Expose chat list for ChatBot.ShowLoadedMessages compatibility
    public List<(string role, string content)> chat
    {
        get
        {
            var result = new List<(string, string)>();
            foreach (var m in history)
                result.Add((m.role, m.content));
            return result;
        }
    }

    public void SetPrompt(string prompt)
    {
        if (SaveLoadHandler.Instance != null)
        {
            SaveLoadHandler.Instance.data.llmSystemPrompt = prompt;
            SaveLoadHandler.Instance.SaveToDisk();
        }
    }

    public void CancelRequests()
    {
        var pending = activeRequest;
        activeRequest = null;
        if (pending == null) return;
        pending.Abort();
        pending.Dispose();
        var finish = finishRequest;
        finishRequest = null;
        finish?.Invoke();
    }

    void OnDisable() => CancelRequests();

    public void ClearHistory()
    {
        CancelRequests();
        history.Clear();
    }

    public void Chat(string userMessage, Action<string> onReply, Action onComplete, Action<string> onError = null)
    {
        CancelRequests();
        var data = SaveLoadHandler.Instance?.data;
        if (!isActiveAndEnabled || data == null || string.IsNullOrWhiteSpace(data.llmAuthToken) ||
            !Uri.TryCreate(data.llmBaseUrl, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            onError?.Invoke("请在设置中检查聊天服务地址和访问令牌。");
            onComplete?.Invoke();
            return;
        }

        finishRequest = onComplete;
        StartCoroutine(ChatCoroutine(userMessage, onReply, onError));
    }

    private IEnumerator ChatCoroutine(string message, Action<string> onReply, Action<string> onError)
    {
        UnityWebRequest req = null;
        try
        {
            req = activeRequest = CreateRequest(message);
            yield return req.SendWebRequest();
            if (activeRequest != req) yield break;
            if (req.result != UnityWebRequest.Result.Success)
            {
                onError?.Invoke($"聊天请求失败，状态码 {req.responseCode}");
                yield break;
            }
            string reply = ExtractText(req.downloadHandler.text);
            if (string.IsNullOrEmpty(reply))
            {
                onError?.Invoke("聊天服务没有返回有效文本。");
                yield break;
            }
            history.Add(new Message { role = "user", content = message });
            history.Add(new Message { role = "assistant", content = reply });
            TrimHistory(SaveLoadHandler.Instance.data.llmMaxMessages);
            onReply?.Invoke(reply);
        }
        finally
        {
            if (activeRequest == req)
            {
                activeRequest = null;
                req?.Dispose();
                var finish = finishRequest;
                finishRequest = null;
                finish?.Invoke();
            }
        }
    }

    private UnityWebRequest CreateRequest(string userMessage)
    {
        var data = SaveLoadHandler.Instance.data;
        TrimHistory(data.llmMaxMessages);

        var messages = new List<Message>(history)
        {
            new Message { role = "user", content = userMessage }
        };

        var payload = new RequestPayload
        {
            model = data.llmModel,
            max_tokens = data.llmMaxTokens,
            system = data.llmSystemPrompt,
            messages = messages
        };

        string url = data.llmBaseUrl.TrimEnd('/') + "/v1/messages";
        string jsonBody = JsonConvert.SerializeObject(payload);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);

        var req = new UnityWebRequest(url, "POST");
        req.uploadHandler = new UploadHandlerRaw(bodyRaw);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("x-api-key", data.llmAuthToken);
        req.SetRequestHeader("anthropic-version", "2023-06-01");
        req.SetRequestHeader("content-type", "application/json");
        req.timeout = 120;

        return req;
    }

    private string ExtractText(string json)
    {
        try
        {
            var resp = JsonConvert.DeserializeObject<ResponsePayload>(json);
            if (resp?.content == null) return null;
            var sb = new StringBuilder();
            foreach (var block in resp.content)
                if (block?.type == "text" && !string.IsNullOrEmpty(block.text))
                    sb.Append(block.text);
            string result = sb.ToString().Trim();
            return result;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private void TrimHistory(int maxMessages)
    {
        if (maxMessages <= 0) return;
        while (history.Count > maxMessages)
            history.RemoveAt(0);
    }

    // Warmup stub for ChatBot.cs compatibility
    public void Warmup(Action callback)
    {
        callback?.Invoke();
    }
}
