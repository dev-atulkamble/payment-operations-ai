namespace Payment.Operations.AI.Domain.Entities;

public class KnowledgeDocument
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;
    public string Content { get; private set; } = string.Empty;
    public string Source { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }
    public bool IsActive { get; private set; }

    public KnowledgeDocument() { }

    public KnowledgeDocument(
        string title,
        string category,
        string content,
        string source)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Document title is required");

        if (string.IsNullOrWhiteSpace(category))
            throw new ArgumentException("Document category is required");

        if (string.IsNullOrWhiteSpace(content))
            throw new ArgumentException("Document content is required");

        if (string.IsNullOrWhiteSpace(source))
            throw new ArgumentException("Document source is required");

        Id = Guid.NewGuid();
        Title = title.Trim();
        Content = content.Trim();
        Category = category.Trim();
        Source = source.Trim();
        CreatedAt = DateTimeOffset.UtcNow;
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}
