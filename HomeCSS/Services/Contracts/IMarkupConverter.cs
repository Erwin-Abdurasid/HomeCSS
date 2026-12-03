namespace HomeCSS.Services.Contracts;

public interface IMarkupConverter
{
    MarkupString? ConvertToMarkup(string? text);
}
