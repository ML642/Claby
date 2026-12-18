namespace Workshop.TextTools;

// Typ internal: zwykły kod innego zestawu nie może odwołać się do niego bezpośrednio.
// GetTypes() nadal widzi jego opis, natomiast GetExportedTypes() go pomija.
internal class HiddenHelper
{
    // Klasa celowo nie ma składowych: służy do porównania widoczności typów.
}
