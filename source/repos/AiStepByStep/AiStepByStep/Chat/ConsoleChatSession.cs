using Microsoft.Extensions.AI;

namespace AiStepByStep.Chat;

// Une seule responsabilité : gérer la conversation console et son historique.
public sealed class ConsoleChatSession(
    IChatClient client,
    ChatOptions options,
    string systemPrompt)
{
    private readonly List<ChatMessage> _history =
    [
        new(ChatRole.System, systemPrompt)
    ];

    public async Task RunAsync()
    {
        Console.WriteLine("Conversation démarrée. Tape /reset pour effacer les échanges ou /exit pour quitter.");
        Console.WriteLine("Le document reste disponible après /reset. Pour le recharger, redémarre le programme.");

        while (true)
        {
            Console.Write("\nToi : ");
            string? question = Console.ReadLine();

            if (question is null || question.Trim() == "/exit")
                break;

            if (question.Trim() == "/reset")
            {
                // Conserve les consignes et le document dans le message System.
                _history.RemoveRange(1, _history.Count - 1);
                Console.WriteLine("Historique effacé. Nouvelle conversation.");
                continue;
            }

            if (string.IsNullOrWhiteSpace(question))
                continue;

            _history.Add(new ChatMessage(ChatRole.User, question));

            // Un délai distinct pour chaque demande.
            using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(3));

            try
            {
                var response = await client.GetResponseAsync(
                    _history, options, timeout.Token);

                Console.WriteLine($"\nAssistant : {response.Text}");
                _history.AddRange(response.Messages);
            }
            catch (HttpRequestException exception)
            {
                _history.RemoveAt(_history.Count - 1);
                Console.WriteLine($"Erreur HTTP : {exception.Message}");
            }
            catch (OperationCanceledException)
            {
                _history.RemoveAt(_history.Count - 1);
                Console.WriteLine("Délai dépassé. Tu peux réessayer.");
            }
        }
    }
}