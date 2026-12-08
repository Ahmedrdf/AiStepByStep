using AiStepByStep.Chat;
using AiStepByStep.Documents;
using AiStepByStep.Prompts;
using AiStepByStep.Chat;
using AiStepByStep.Documents;
using AiStepByStep.Prompts;
using Microsoft.Extensions.AI;
using OllamaSharp;
using OllamaSharp.Models;

// Program assemble les composants ; chaque classe porte un concept.
try
{
    var documentPath = Path.Combine(
        AppContext.BaseDirectory, "Documents", "guide-rh.txt");

    var loader = new TextDocumentLoader();
    string document = await loader.LoadAsync(documentPath);
    Console.WriteLine($"Document chargé : guide-rh.txt ({document.Length} caractères).");
    Console.WriteLine("Exercice : contexte documentaire intégral, avant la recherche RAG.");

    var promptBuilder = new DocumentPromptBuilder();
    string systemPrompt = promptBuilder.Build(document, "guide-rh.txt");

    using IChatClient client = new OllamaApiClient(
        new Uri("http://localhost:11434"), "qwen3.5:4b");

    var options = new ChatOptions();
    options.AddOllamaOption(OllamaOption.Think, false);

    var session = new ConsoleChatSession(client, options, systemPrompt);
    await session.RunAsync();
}
catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
{
    Console.Error.WriteLine($"Impossible de charger le document : {exception.Message}");
    Environment.ExitCode = 1;
}