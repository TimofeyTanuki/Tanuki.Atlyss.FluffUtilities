using System.Collections.Generic;
using Tanuki.Atlyss.API.Core.Commands;
using Tanuki.Atlyss.FluffUtilities.Extensions;
using Tanuki.Atlyss.FluffUtilities.Helpers;

namespace Tanuki.Atlyss.FluffUtilities.Commands;

[CommandMetadata(EExecutionSide.Server, typeof(Core.Policies.Commands.Caller.Player))]
internal sealed class Immortality : ICommand
{
    private static readonly HashSet<Player> ImmortalPlayers;
    private static Game.Providers.Player PlayerProvider => Game.Tanuki.Instance.Providers.Player;

    static Immortality()
    {
        ImmortalPlayers = [];

        Main.Instance.OnUnload += OnUnload;
        Game.Patches.AtlyssNetworkManager.OnStopClient.OnPrefix += OnStopClient;
        Main.Instance.Managers.NessieEasySettings.OnSettingsApplied += OnSettingsApplied;
    }

    private static void OnSettingsApplied()
    {
        if (Configuration.Instance.Commands.AllowPrivilegedCommandsForAll.Value)
            return;

        bool saveHostState = ImmortalPlayers.Contains(Player._mainPlayer);

        ImmortalPlayers.Clear();

        if (saveHostState)
            ImmortalPlayers.Add(Player._mainPlayer);
    }

    private static void OnStopClient()
    {
        PlayerProvider.OnPlayerRemoved -= OnPlayerRemoved;
        OnUnload();
    }

    private static void OnPlayerRemoved(Player player) =>
        Disable(player);

    private static void OnUnload()
    {
        ImmortalPlayers.Clear();
        StopObserving();
    }

    public void Execute(IContext context)
    {
        Core.Types.Commands.Callers.Player caller = (Core.Types.Commands.Callers.Player)context.Caller;
        Player player = caller.Instance;

        if (!player)
            return;

        if (!player._isHostPlayer && !Configuration.Instance.Commands.AllowPrivilegedCommandsForAll.Value)
            return;

        if (ImmortalPlayers.Contains(player))
            Disable(player);
        else
            Enable(player);
    }

    private void Enable(Player player)
    {
        if (!ImmortalPlayers.Add(player))
            return;

        player._pVisual.Rpc_VanitySparkleEffect();
        Chat.SendTranslatedGlobalMessage("Commands.Immortality.Enabled", player.GetUniversalIdentityDisplay());

        if (ImmortalPlayers.Count > 1)
            return;

        StartObserving();
    }

    private static void Disable(Player player)
    {
        if (!ImmortalPlayers.Remove(player))
            return;

        player._pVisual.Rpc_PoofSmokeEffect();
        Chat.SendTranslatedGlobalMessage("Commands.Immortality.Disabled", player.GetUniversalIdentityDisplay());

        if (ImmortalPlayers.Count == 0)
            StopObserving();
    }

    private static void StartObserving()
    {
        PlayerProvider.OnPlayerRemoved += OnPlayerRemoved;
        Game.Patches.StatusEntity.Take_Damage.OnPrefix += OnStatusEntityTakeDamagePrefix;
    }

    private static void StopObserving()
    {
        Game.Patches.StatusEntity.Take_Damage.OnPrefix -= OnStatusEntityTakeDamagePrefix;
        PlayerProvider.OnPlayerRemoved -= OnPlayerRemoved;
    }

    private static void OnStatusEntityTakeDamagePrefix(StatusEntity StatusEntity, ref DamageStruct DamageStruct, ref bool ShouldAllow)
    {
        if (!ImmortalPlayers.Contains(StatusEntity._isPlayer))
            return;

        ShouldAllow = false;
        StatusEntity.Rpc_DisplayBlockHitEffect(StatusEntity, 1, false, DamageStruct._damageType == DamageType.Mind, DamageStruct._colliderHitPoint);
        // StatusEntity.Rpc_DisplayBlockHitEffect(StatusEntity, 1, false, DamageStruct._colliderHitPoint); // For QA-build
    }
}