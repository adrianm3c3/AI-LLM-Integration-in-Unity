using System.Collections;
using System.Text;
using System.Text.RegularExpressions;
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
                        "You may optionally include exactly one movement command at the end " +
                        "using this format: [MOVE:left], [MOVE:center], or [MOVE:right]. " +
                        "Only include a MOVE command if the user clearly asks you to move or choose a position. " +
                        "Otherwise just reply normally with no MOVE command."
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

        Debug.Log("Raw Ollama HTTP response: " + request.downloadHandler.text);

        ChatResponse response = null;

        try
        {
            response = JsonUtility.FromJson<ChatResponse>(request.downloadHandler.text);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to parse Ollama wrapper JSON: " + e.Message);
            chatOutput.text += "\nNPC: [Invalid Ollama response]";
            yield break;
        }

        if (response == null || response.message == null || string.IsNullOrEmpty(response.message.content))
        {
            chatOutput.text += "\nNPC: [No valid response]";
            yield break;
        }

        string rawReply = response.message.content.Trim();
        Debug.Log("Raw model reply: " + rawReply);

        string cleanedReply = RemoveMoveCommand(rawReply, out string moveCommand);

        chatOutput.text += $"\nNPC: {cleanedReply}";

        if (!string.IsNullOrEmpty(moveCommand))
        {
            MoveToNamedPosition(moveCommand);
        }
    }

    private string RemoveMoveCommand(string text, out string moveCommand)
    {
        moveCommand = null;

        Match match = Regex.Match(text, @"\[MOVE:(left|center|right)\]", RegexOptions.IgnoreCase);

        if (!match.Success)
            return text;

        moveCommand = match.Groups[1].Value.ToLower();

        string cleaned = Regex.Replace(text, @"\s*\[MOVE:(left|center|right)\]\s*", "", RegexOptions.IgnoreCase).Trim();

        return string.IsNullOrEmpty(cleaned) ? "Moving." : cleaned;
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