using Tanuki.Atlyss.FluffUtilities.Extensions;

namespace Tanuki.Atlyss.FluffUtilities.Helpers;

internal sealed class Chat
{
    public static void AddTranslatedMessage(string translationKey, params object[] placeholder) =>
        Core.Tanuki.Instance.Managers.Chat.AddMessage(Main.Translate(translationKey, placeholder));

    public static void AddMessage(string message) =>
        Core.Tanuki.Instance.Managers.Chat.AddMessage(message);

    public static void SendTranslatedGlobalMessage(string translationKey, params object[] placeholder) =>
        Core.Tanuki.Instance.Managers.Chat.SendGlobalMessage(Main.Translate(translationKey, placeholder));
}
