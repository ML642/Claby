namespace Plugin.Common;

// Wspólny kontrakt: host i wszystkie pluginy używają tego samego interfejsu.
// Zestaw Plugin.Common jest udostępniany przez kontekst Default hosta.
public interface ITextPlugin
{
    string ApplyOperation(string input);
}
