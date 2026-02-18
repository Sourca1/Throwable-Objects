using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using KeybindLib.Classes;
using Photon.Realtime;
using Photon.Pun;
using ExitGames.Client.Photon;
using System;
using BepInEx.Configuration;

namespace ThrowableObjects
{
    [BepInPlugin("Sourca.ThrowableObjects", "Throwable Objects", "1.0.2")]
    [BepInDependency("bulletbot.keybindlib", BepInDependency.DependencyFlags.HardDependency)]
    public class ThrowableObjects : BaseUnityPlugin, IOnEventCallback 
    {
        internal static ThrowableObjects Instance { get; private set; } = null!;
        internal new static ManualLogSource Logger => Instance._logger;
        private ManualLogSource _logger => base.Logger;
        internal Harmony? Harmony { get; set; }
        public Keybind throwKey;
        public ConfigEntry<float> ThrowPower;
        public const byte ThrowEventCode = 123;
        private bool _callbacks;

        private void Awake()
        {
            Instance = this;

            // Prevent the plugin from being deleted
            this.gameObject.transform.parent = null;
            this.gameObject.hideFlags = HideFlags.HideAndDontSave;

            Patch();

            Logger.LogInfo($"{Info.Metadata.GUID} v{Info.Metadata.Version} has loaded!");

            throwKey = Keybinds.Bind("Throw Object", "<Keyboard>/f");

            ThrowPower = base.Config.Bind<float>("General", "Throw Power", 15f, new ConfigDescription("The power of your thorw.", new AcceptableValueRange<float>(0f, 100f), Array.Empty<object>()));
        }

        public static float GetThrowPower()
        {
            return Instance.ThrowPower.Value;
        }

        public bool IsGameReady()
        {
            if (SemiFunc.MenuLevel()) return false;
            if (!SemiFunc.PlayerAvatarLocal()) return false;
            return true;
        }
        private void Update()
        {
            

            if (IsGameReady())
            {
                if (!_callbacks)
                {
                    PhotonNetwork.AddCallbackTarget(this);
                    _callbacks = true;
                }
            }
            else
            {
                if (_callbacks)
                {
                    PhotonNetwork.RemoveCallbackTarget(this);
                    _callbacks = false;
                }
            }
        }

        private void OnDestroy()
        {
            if(_callbacks)
            {
                PhotonNetwork.RemoveCallbackTarget(this);
            }
        }

        internal void ApplyThrow(int viewID, Vector3 forward, Vector3 right)
        {
            PhotonView pv = PhotonView.Find(viewID);
            if (pv == null) {  return; }

            Rigidbody rb = pv.GetComponent<Rigidbody>();
            if (rb == null) { return; }

            rb.AddForce(forward * GetThrowPower(), ForceMode.Impulse);
            rb.AddTorque(right * GetThrowPower(), ForceMode.Impulse);
        }

        internal void ApplyThrowObject(PhysGrabObject Object, Vector3 forward, Vector3 right)
        {

            Rigidbody rb = Object.rb;
            if (rb == null) {  return; }

            rb.AddForce(forward * GetThrowPower(), ForceMode.Impulse);
            rb.AddTorque(right * GetThrowPower(), ForceMode.Impulse);

        }


        public void OnEvent(EventData photonEvent)
        {
            if (photonEvent.Code != ThrowEventCode) return;
            if (!SemiFunc.IsMasterClientOrSingleplayer()) { return; }
            if (!IsGameReady()){   return; }

            object[] data = (object[])photonEvent.CustomData;

            int viewID = (int)data[0];
            Vector3 forward = (Vector3)data[1];
            Vector3 right = (Vector3)data[2];
            ApplyThrow(viewID, forward, right);
            
        }



        internal void Patch()
        {
            Harmony ??= new Harmony(Info.Metadata.GUID);
            Harmony.PatchAll();
        }

        internal void Unpatch()
        {
            Harmony?.UnpatchSelf();
        }
    }
}