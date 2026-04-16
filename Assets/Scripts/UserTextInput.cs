using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChatInputHandler : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private Button sendButton;
    [SerializeField] private TMP_Text chatOutput;
    [SerializeField] private LocalLLM llm;

    private void Start()
    {
        sendButton.onClick.AddListener(SendMessage);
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

    async void SendMessage()
    {
        string userMessage = inputField.text.Trim();
        if (string.IsNullOrEmpty(userMessage)) return;

        chatOutput.text += $"\nUser: {userMessage}";
        inputField.text = "";

        string response = await llm.Ask(userMessage);

        chatOutput.text += $"\nNPC: {response}";
        inputField.ActivateInputField();
    }
}