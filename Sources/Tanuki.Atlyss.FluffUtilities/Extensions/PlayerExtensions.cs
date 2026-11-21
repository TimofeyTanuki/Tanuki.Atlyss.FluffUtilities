namespace Tanuki.Atlyss.FluffUtilities.Extensions;

public static class PlayerExtensions
{
    extension(Player player)
    {
        public string GetUniversalIdentityDisplay() =>
            Main.Translate(
                "Helpers.Player.UniversalIdentityDisplay",
                player.netId,
                player._nickname,
                string.IsNullOrEmpty(player._globalNickname) ?
                    string.Empty
                    :
                    Main.Translate("Helpers.Player.UniversalIdentityDisplay.GlobalNickname", player._globalNickname)
            );
    }
}
