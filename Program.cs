using Demo03.Plugins;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Ollama;

var builder = Kernel.CreateBuilder();

builder.AddOllamaChatCompletion(
    modelId: "qwen2.5:3b", 
    endpoint: new Uri("http://localhost:11434")
);

builder
    .Services
    .AddLogging(x=> x.AddConsole()
        .SetMinimumLevel(LogLevel.Trace));

Kernel kernel = builder.Build();
var chatCompletionService = kernel.GetRequiredService<IChatCompletionService>();

kernel.Plugins.AddFromType<ProductPlugin>("Produtos");

OllamaPromptExecutionSettings settings = new()
{
    FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(autoInvoke: true)
};

var history = new ChatHistory();

string? prompt;

do
{
    Console.Write("Usuário > ");
    prompt = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(prompt))
        break;

    history.AddUserMessage(prompt);

    try
    {
        var result = await chatCompletionService.GetChatMessageContentAsync(
            history,
            executionSettings: settings,
            kernel: kernel);

        Console.WriteLine("Assistente > " + result);

        history.AddMessage(result.Role, result.Content ?? string.Empty);
    }   
    catch (Exception ex)
    {
        Console.WriteLine($"Ocorreu um erro: {ex.Message}");

        history.RemoveAt(history.Count - 1);
    }

} while (true);
