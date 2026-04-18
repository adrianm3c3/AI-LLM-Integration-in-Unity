using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class OllamaPositionChooser : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private TMP_Text chatOutput;

    [Header("Ollama")]
    [SerializeField] private string ollamaUrl = "http://localhost:11434/api/chat";
    [SerializeField] private string modelName = "phi3:3.8b";

    [Header("Object + Predefined Positions")]
    [SerializeField] private Transform objectToMove;
    [SerializeField] private Transform leftPoint;
    [SerializeField] private Transform centerPoint;
    [SerializeField] private Transform rightPoint;
    [SerializeField] private float moveSpeed = 5f;

    private Coroutine moveCoroutine;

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

    [System.Serializable]
    public class PositionChoice
    {
        public string position;
        public string reply;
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
                    content =
                        "You are a fictional character. Stay in character and reply briefly. " +
                        "Choose exactly one position from this list: [left, center, right]. " +
                        "Return ONLY valid JSON in this exact format: " +
                        "{\"position\":\"left\",\"reply\":\"I'll go over here.\"}"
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

        if (response == null || response.message == null || string.IsNullOrEmpty(response.message.content))
        {
            chatOutput.text += "\nNPC: [No valid response]";
            yield break;
        }

        PositionChoice choice = JsonUtility.FromJson<PositionChoice>(response.message.content);

        if (choice == null || string.IsNullOrEmpty(choice.position))
        {
            chatOutput.text += "\nNPC: [Invalid position response]";
            yield break;
        }

        chatOutput.text += $"\nNPC: {choice.reply}";
        MoveToNamedPosition(choice.position.ToLower());
    }

    private void MoveToNamedPosition(string positionName)
    {
        Transform target = null;

        switch (positionName)
        {
            case "left":
                target = leftPoint;
                break;
            case "center":
                target = centerPoint;
                break;
            case "right":
                target = rightPoint;
                break;
            default:
                Debug.LogWarning("Unknown position: " + positionName);
                return;
        }

        if (moveCoroutine != null)
            StopCoroutine(moveCoroutine);

        moveCoroutine = StartCoroutine(SmoothMove(objectToMove, target.position));
    }

    private IEnumerator SmoothMove(Transform obj, Vector3 targetPos)
    {
        while (Vector3.Distance(obj.position, targetPos) > 0.01f)
        {
            obj.position = Vector3.MoveTowards(obj.position, targetPos, moveSpeed * Time.deltaTime);
            yield return null;
        }

        obj.position = targetPos;
    }
}