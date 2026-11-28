using Steamworks;
using System.Collections.Generic;
using Tanuki.Atlyss.FluffUtilities.Extensions;
using Tanuki.Atlyss.FluffUtilities.Helpers;

namespace Tanuki.Atlyss.FluffUtilities.Services;

public sealed class ClientHello
{
    private static Network.Routers.Packets packetsRouter = null!;
    private readonly Packets.ClientHello clientHelloPacket;
    private readonly Dictionary<Player, Packets.ClientHello> clientHelloData;

    public IReadOnlyDictionary<Player, Packets.ClientHello> ClientHelloData => clientHelloData;

    public bool ShouldSendMessageOnPluginClientJoined => Configuration.Instance.ClientHello.OtherPluginClientJoinMessage.Value;

    private bool waitForFirstLoad = false;

    public ClientHello()
    {
        Game.Patches.Player.OnStartAuthority.OnPostfix += OnStartAuthority;
        Game.Patches.AtlyssNetworkManager.OnStopClient.OnPrefix += OnStopClient;

        Game.Tanuki.OnInitialized += OnGameInitialized;
        Network.Tanuki.OnInitialized += OnNetworkInitialized;

        clientHelloPacket = new()
        {
            Version = PluginInfo.VERSION
        };

        clientHelloData = [];
    }

    private void SetWaitForFirstLoadState(bool state)
    {
        if (waitForFirstLoad == state)
            return;

        if (state)
            Game.Patches.LoadSceneManager.Init_LoadScreenDisable.OnPostfix += OnFirstLoad;
        else
            Game.Patches.LoadSceneManager.Init_LoadScreenDisable.OnPostfix -= OnFirstLoad;

        waitForFirstLoad = state;
    }

    private void OnFirstLoad()
    {
        SetWaitForFirstLoadState(false);

        packetsRouter.SendPacketToLobbyChat(clientHelloPacket);
    }

    private void OnGameInitialized()
    {
        Game.Tanuki.Instance.Providers.Player.OnPlayerLoaded += SendClientHelloToLoadedPlayer;
        Game.Tanuki.Instance.Providers.Player.OnPlayerRemoved += RemoveClientHello;
    }

    private void RemoveClientHello(Player player) =>
        clientHelloData.Remove(player);

    private void SendClientHelloToLoadedPlayer(Player player)
    {
        if (player.isLocalPlayer)
            return;

        if (!ulong.TryParse(player._steamID, out ulong steamId))
            return;

        packetsRouter.SendPacketToUser(new(steamId), clientHelloPacket, out EResult _);
    }

    private void OnNetworkInitialized()
    {
        Network.Tanuki network = Network.Tanuki.Instance;
        packetsRouter = network.Routers.Packets;

        network.Registers.Packets.Register<Packets.ClientHello>();
        network.Managers.Packets.AddHandler<Packets.ClientHello>(HandleClientInfoPacket);
    }

    private void HandleClientInfoPacket(CSteamID sender, Packets.ClientHello clientHello)
    {
        Player? player = Game.Tanuki.Instance.Providers.Player.FindBySteamId(sender);

        if (player is null)
            return;

        if (player.isLocalPlayer)
            return;

        bool updatedPacket = clientHelloData.ContainsKey(player);
        clientHelloData[player] = clientHello;

        if (waitForFirstLoad || updatedPacket || !ShouldSendMessageOnPluginClientJoined)
            return;

        Chat.AddTranslatedMessage(
            "Services.ClientHello.JoinMessage",
            player.GetUniversalIdentityDisplay(),
            clientHello.Version
        );
    }

    private void OnStartAuthority(Player player)
    {
        if (AtlyssNetworkManager._current._soloMode)
            return;

        SetWaitForFirstLoadState(true);
    }

    private void OnStopClient()
    {
        SetWaitForFirstLoadState(false);

        clientHelloData.Clear();
    }
}
