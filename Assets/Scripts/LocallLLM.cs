using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using LLama;
using LLama.Common;
using TMPro;
using UnityEngine;

public class LocalLLM : MonoBehaviour
{
    private StatelessExecutor executor;

    async void Awake()
    {
        string modelPath = Path.Combine(
            Application.streamingAssetsPath,
            "Models",
            "Phi-3-mini-4k-instruct-q4.gguf"
        );

        var parameters = new ModelParams(modelPath)
        {
            ContextSize = 1024
        };

        var model = LLamaWeights.LoadFromFile(parameters);
        executor = new StatelessExecutor(model, parameters);

        Debug.Log("Local LLM loaded.");
    }

    public async System.Threading.Tasks.Task<string> Ask(string userInput)
    {
        string prompt =
            "You are a fantasy NPC. Reply briefly.\n" +
            $"User: {userInput}\nAssistant:";

        StringBuilder output = new StringBuilder();

        var inferenceParams = new InferenceParams()
        {
            MaxTokens = 100,
            AntiPrompts = new List<string> { "User:" }
        };

        await foreach (string token in executor.InferAsync(prompt, inferenceParams))
        {
            output.Append(token);
        }

        return output.ToString();
    }
}