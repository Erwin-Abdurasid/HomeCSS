
namespace HomeCSS.Services;

public class MarkupConverter : IMarkupConverter
{
    public MarkupString? ConvertToMarkup(string? text)
    {
        MarkupString? newText = null;

        if (text != null)
            newText = (MarkupString)text;

        return newText;
    }
}
