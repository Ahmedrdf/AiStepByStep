namespace AiStepByStep.Documents;

// Une seule responsabilité : lire un fichier texte non vide.
public sealed class TextDocumentLoader
{
    public async Task<string> LoadAsync(
        string path,
        CancellationToken cancellationToken = default)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("Le document est introuvable.", path);

        string content = await File.ReadAllTextAsync(path, cancellationToken);

        if (string.IsNullOrWhiteSpace(content))
            throw new InvalidDataException("Le document est vide.");

        return content;
    }
}
