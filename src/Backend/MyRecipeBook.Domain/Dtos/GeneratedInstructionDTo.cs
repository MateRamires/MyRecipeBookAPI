namespace MyRecipeBook.Domain.Dtos;

public record class GeneratedInstructionDto
{
    public int Step { get; init; }
    public string Text { get; init; } = string.Empty;
}
