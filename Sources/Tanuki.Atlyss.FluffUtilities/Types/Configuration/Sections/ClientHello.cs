using BepInEx.Configuration;

namespace Tanuki.Atlyss.FluffUtilities.Types.Configuration.Sections;

internal sealed class ClientHello(ConfigFile configFile)
{
    private const string SECTION_NAME = "ClientHello";

    public readonly ConfigEntry<bool> OtherPluginClientJoinMessage = configFile.Bind(SECTION_NAME, "OtherPluginClientJoinMessage", true);
    public readonly ConfigEntry<bool> UniversalPresenceOnJoin = configFile.Bind(SECTION_NAME, "UniversalPresenceOnJoin", true);

}
