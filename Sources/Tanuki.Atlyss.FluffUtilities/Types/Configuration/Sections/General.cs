using BepInEx.Configuration;

namespace Tanuki.Atlyss.FluffUtilities.Types.Configuration.Sections;

internal sealed class General(ConfigFile configFile)
{
    private const string SECTION_NAME = "General";

    public readonly ConfigEntry<bool> PresenceEffectsOnJoin = configFile.Bind(SECTION_NAME, "PresenceEffectsOnJoin", true);

}
