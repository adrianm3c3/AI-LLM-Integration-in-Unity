using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChatInputHandler : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private Button sendButton;
    [SerializeField] private TMP_Text chatOutput;

    private void Start()
    {
        sendButton.onClick.AddListener(SendMessage);

        // Optional: let Enter submit too
        inputField.onSubmit.AddListener(OnSubmitFromInput);
    }

    private void OnDestroy()
    {
        sendButton.onClick.RemoveListener(SendMessage);
        inputField.onSubmit.RemoveListener(OnSubmitFromInput);
    }

    private void OnSubmitFromInput(string text)
    {
        SendMessage();
    }

    public void SendMessage()
    {
        string userMessage = inputField.text.Trim();

        if (string.IsNullOrEmpty(userMessage))
            return;

        chatOutput.text += $"\nUser: {userMessage}";

        // This is where your LLM call will go later
        Debug.Log("Sending to system: " + userMessage);

        inputField.text = "";
        inputField.ActivateInputField();
    }
}