using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class OllamaChat : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private TMP_Text chatOutput;

    [Header("Ollama")]
    [SerializeField] private string ollamaUrl = "http://localhost:11434/api/chat";
    [SerializeField] private string modelName = "phi3:3.8b";

    [System.Serializable]
    public class Message
    {
        public string role;
        public string content;
    }

    [System.Serializable]
    public class ChatRequest
    {
        public string model;
        public bool stream;
        public Message[] messages;
    }

    [System.Serializable]
    public class ChatResponseMessage
    {
        public string role;
        public string content;
    }

    [System.Serializable]
    public class ChatResponse
    {
        public string model;
        public ChatResponseMessage message;
        public bool done;
    }

    public void SendMessageToOllama()
    {
        string userText = inputField.text.Trim();
        if (string.IsNullOrEmpty(userText)) return;

        chatOutput.text += $"\nYou: {userText}";
        inputField.text = "";

        StartCoroutine(PostToOllama(userText));
    }

    private IEnumerator PostToOllama(string userText)
    {
        ChatRequest requestData = new ChatRequest
        {
            model = modelName,
            stream = false,
            messages = new Message[]
            {
                new Message
                {
                    role = "system",
                    content = "You are a fictional character. Stay in character and reply briefly."
                },
                new Message
                {
                    role = "user",
                    content = userText
                }
            }
        };

        string json = JsonUtility.ToJson(requestData);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        using UnityWebRequest request = new UnityWebRequest(ollamaUrl, "POST");
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            chatOutput.text += $"\nNPC: [Error] {request.error}";
            yield break;
        }

        ChatResponse response = JsonUtility.FromJson<ChatResponse>(request.downloadHandler.text);

        if (response != null && response.message != null)
        {
            chatOutput.text += $"\nNPC: {response.message.content}";
        }
        else
        {
            chatOutput.text += "\nNPC: [No valid response]";
        }
    }
}