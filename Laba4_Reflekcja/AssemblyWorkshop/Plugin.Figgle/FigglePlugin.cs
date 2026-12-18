using Figgle.Fonts;
using Plugin.Common;

namespace Plugin.Figgle;

// Plugin korzysta z zewnętrznej biblioteki do tworzenia napisów ASCII.
// Host zna tylko ITextPlugin; Figgle.Fonts i Figgle ładuje PluginLoadContext.
public class FigglePlugin : ITextPlugin
{
    public string ApplyOperation(string input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return FiggleFonts.Standard.Render(input);
    }
}
