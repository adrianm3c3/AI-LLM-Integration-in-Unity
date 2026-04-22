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

        sendButton.interactable = false;
        inputField.interactable = false;
    }

    private void Update()
    {
        bool ready = llm != null && llm.IsReady;
        sendButton.interactable = ready;
        inputField.interactable = ready;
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

    public async void SendMessage()
    {
        if (llm == null || !llm.IsReady)
        {
            chatOutput.text += "\nNPC: [LLM not ready yet]";
            return;
        }

        string userMessage = inputField.text.Trim();
        if (string.IsNullOrEmpty(userMessage)) return;

        chatOutput.text += $"\nUser: {userMessage}";
        inputField.text = "";

        string response = await llm.Ask(userMessage);
        chatOutput.text += $"\nNPC: {response}";

        inputField.ActivateInputField();
    }
}