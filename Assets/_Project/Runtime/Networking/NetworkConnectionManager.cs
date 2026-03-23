using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Fusion;
using Fusion.Sockets;
using Photon.Voice.Fusion;
using Photon.Voice.Unity;
using UnityEngine;

namespace VRMultiplayer
{
    public sealed class NetworkConnectionManager : MonoBehaviour, INetworkRunnerCallbacks
    {
        [SerializeField] private MultiplayerSessionConfig sessionConfig;
        [SerializeField] private SpawnPointProvider spawnPointProvider;

        private NetworkRunner runner;
        private FusionVoiceClient voiceClient;
        private Recorder primaryRecorder;
        private RoomStatusHud roomStatusHud;
        private bool isStarting;
        private string connectionStatus = MultiplayerProjectConstants.DefaultConnectionStatus;

        public MultiplayerSessionConfig SessionConfig => sessionConfig;
        public NetworkRunner Runner => runner;

        private void Awake()
        {
            Application.runInBackground = MultiplayerProjectConstants.EnableRunInBackground;
            DeactivateLegacySceneObjects();
            roomStatusHud = RoomStatusHud.CreateRuntimeHud();
            roomStatusHud.SetConnectionStatus(connectionStatus);
            roomStatusHud.SetPlayerCount(0, sessionConfig != null ? sessionConfig.MaxPlayers : MultiplayerProjectConstants.DefaultMaxPlayers);
        }

        private void Start()
        {
            if (sessionConfig != null && sessionConfig.AutoConnectOnStart)
            {
                _ = StartSessionAsync();
            }
        }

        private void Update()
        {
            UpdateHud();
        }

        private void OnDestroy()
        {
            if (runner != null && runner.IsRunning)
            {
                runner.Shutdown();
            }
        }

        public async Task StartSessionAsync()
        {
            if (isStarting || (runner != null && runner.IsRunning))
            {
                return;
            }

            ResolveSceneReferences();

            if (!ValidateConfiguration())
            {
                return;
            }

            isStarting = true;
            connectionStatus = "Connecting...";
            UpdateHud();

            runner = CreateRunner();

            StartGameResult startResult = await runner.StartGame(new StartGameArgs
            {
                GameMode = sessionConfig.GameMode,
                SessionName = sessionConfig.SessionName,
                PlayerCount = sessionConfig.MaxPlayers
            });

            isStarting = false;

            if (startResult.Ok)
            {
                connectionStatus = $"Connected to {sessionConfig.SessionName}";
                UpdateHud();
                return;
            }

            connectionStatus = $"Connection failed: {startResult.ShutdownReason}";
            Debug.LogError(
                $"Failed to start Fusion session. Reason: {startResult.ShutdownReason}. Details: {startResult.ErrorMessage}",
                this);

            if (runner != null)
            {
                Destroy(runner.gameObject);
                runner = null;
            }

            UpdateHud();
        }

        private NetworkRunner CreateRunner()
        {
            GameObject runnerObject = new GameObject(sessionConfig.RunnerObjectName);
            runnerObject.AddComponent<NetworkObjectProviderDefault>();

            NetworkRunner createdRunner = runnerObject.AddComponent<NetworkRunner>();
            createdRunner.ProvideInput = false;

            voiceClient = runnerObject.AddComponent<FusionVoiceClient>();
            voiceClient.AutoConnectAndJoin = true;
            voiceClient.UseFusionAppSettings = true;
            voiceClient.UseFusionAuthValues = true;

            GameObject recorderObject = new GameObject("Recorder");
            recorderObject.transform.SetParent(runnerObject.transform, false);

            primaryRecorder = recorderObject.AddComponent<Recorder>();
            primaryRecorder.SourceType = Recorder.InputSourceType.Microphone;
            primaryRecorder.TransmitEnabled = true;
            primaryRecorder.RecordingEnabled = true;
            primaryRecorder.RecordWhenJoined = true;

            voiceClient.PrimaryRecorder = primaryRecorder;

            createdRunner.AddCallbacks(this, voiceClient);
            return createdRunner;
        }

        private void ResolveSceneReferences()
        {
            if (spawnPointProvider == null)
            {
                spawnPointProvider = FindAnyObjectByType<SpawnPointProvider>();
            }
        }

        private bool ValidateConfiguration()
        {
            if (sessionConfig == null)
            {
                connectionStatus = "Missing session config";
                Debug.LogError("Multiplayer session config is missing.", this);
                UpdateHud();
                return false;
            }

            if (sessionConfig.PlayerAvatarPrefab == null)
            {
                connectionStatus = "Missing player prefab";
                Debug.LogError("Multiplayer session config is missing a player avatar prefab.", this);
                UpdateHud();
                return false;
            }

            if (sessionConfig.PlayerAvatarPrefab.GetComponent<SimpleNetworkPlayer>() == null)
            {
                connectionStatus = "Player prefab is incompatible";
                Debug.LogError("The configured player prefab does not contain the expected SimpleNetworkPlayer component.", this);
                UpdateHud();
                return false;
            }

            return true;
        }

        private void SpawnLocalPlayer(NetworkRunner runner)
        {
            if (runner == null || sessionConfig == null)
            {
                return;
            }

            if (runner.TryGetPlayerObject(runner.LocalPlayer, out _))
            {
                return;
            }

            Vector3 spawnPosition = Vector3.zero;
            Quaternion spawnRotation = Quaternion.identity;

            if (spawnPointProvider != null &&
                spawnPointProvider.TryGetSpawnPose(runner.LocalPlayer, out Vector3 configuredPosition, out Quaternion configuredRotation))
            {
                spawnPosition = configuredPosition;
                spawnRotation = configuredRotation;
            }

            NetworkObject playerAvatar = runner.Spawn(
                sessionConfig.PlayerAvatarPrefab,
                spawnPosition,
                spawnRotation,
                runner.LocalPlayer);

            if (playerAvatar != null)
            {
                runner.SetPlayerObject(runner.LocalPlayer, playerAvatar);
            }
        }

        private void UpdateHud()
        {
            if (roomStatusHud == null)
            {
                return;
            }

            int currentPlayers = 0;
            int maxPlayers = sessionConfig != null ? sessionConfig.MaxPlayers : MultiplayerProjectConstants.DefaultMaxPlayers;

            if (runner != null && runner.IsRunning)
            {
                currentPlayers = runner.SessionInfo.IsValid ? runner.SessionInfo.PlayerCount : 1;
            }

            roomStatusHud.SetConnectionStatus(connectionStatus);
            roomStatusHud.SetPlayerCount(currentPlayers, maxPlayers);
        }

        private static void DeactivateLegacySceneObjects()
        {
            foreach (LocalRigPoseSource rigPoseSource in FindObjectsByType<LocalRigPoseSource>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                rigPoseSource.gameObject.SetActive(false);
            }
        }

        public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
        {
            if (player == runner.LocalPlayer)
            {
                SpawnLocalPlayer(runner);
            }

            connectionStatus = $"Connected to {sessionConfig.SessionName}";
            UpdateHud();
        }

        public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
        {
            if (runner.TryGetPlayerObject(player, out NetworkObject playerObject) && playerObject != null && playerObject.HasStateAuthority)
            {
                runner.Despawn(playerObject);
            }

            UpdateHud();
        }

        public void OnConnectedToServer(NetworkRunner runner)
        {
            connectionStatus = $"Connected to {sessionConfig.SessionName}";
            UpdateHud();
        }

        public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason)
        {
            connectionStatus = $"Disconnected: {reason}";
            UpdateHud();
        }

        public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason)
        {
            connectionStatus = $"Connect failed: {reason}";
            UpdateHud();
        }

        public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
        {
            if (runner == this.runner)
            {
                this.runner = null;
                voiceClient = null;
                primaryRecorder = null;
                isStarting = false;
                connectionStatus = shutdownReason == ShutdownReason.Ok
                    ? MultiplayerProjectConstants.DefaultConnectionStatus
                    : $"Shutdown: {shutdownReason}";
                UpdateHud();
            }
        }

        public void OnInput(NetworkRunner runner, NetworkInput input)
        {
        }

        public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input)
        {
        }

        public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token)
        {
        }

        public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message)
        {
        }

        public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList)
        {
        }

        public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data)
        {
        }

        public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken)
        {
        }

        public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ArraySegment<byte> data)
        {
        }

        public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress)
        {
        }

        public void OnSceneLoadDone(NetworkRunner runner)
        {
        }

        public void OnSceneLoadStart(NetworkRunner runner)
        {
        }

        public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player)
        {
        }

        public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player)
        {
        }
    }
}
