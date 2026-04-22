using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using LLama;
using LLama.Common;
using UnityEngine;

public class LocalLLM : MonoBehaviour
{
    private StatelessExecutor executor;
    public bool IsReady { get; private set; }
    public string LoadError { get; private set; }

    private async void Awake()
    {
        await Initialize();
    }

    private async Task Initialize()
    {
        try
        {
            string modelPath = Path.Combine(
                Application.streamingAssetsPath,
                "Models",
                "Phi-3-mini-4k-instruct-q4.gguf"
            );

            if (!File.Exists(modelPath))
            {
                LoadError = "Model file not found: " + modelPath;
                Debug.LogError(LoadError);
                return;
            }

            var parameters = new ModelParams(modelPath)
            {
                ContextSize = 1024
            };

            await Task.Run(() =>
            {
                var model = LLamaWeights.LoadFromFile(parameters);
                executor = new StatelessExecutor(model, parameters);
            });

            IsReady = true;
            Debug.Log("Local LLM loaded.");
        }
        catch (System.Exception e)
        {
            LoadError = e.Message;
            Debug.LogError("Failed to load LocalLLM: " + e);
        }
    }

    public async Task<string> Ask(string userInput)
    {
        if (!IsReady || executor == null)
            return "[LLM still loading or failed to load]";

        string prompt =
            "You are a fantasy NPC. Reply briefly.\n" +
            $"User: {userInput}\nAssistant:";

        StringBuilder output = new StringBuilder();

        var inferenceParams = new InferenceParams
        {
            MaxTokens = 100,
            AntiPrompts = new List<string> { "User:" }
        };

        await foreach (string token in executor.InferAsync(prompt, inferenceParams))
        {
            output.Append(token);
        }

        return output.ToString().Trim();
    }
}