using ExitGames.Client.Photon;
using HarmonyLib;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

[HarmonyPatch(typeof(PhysGrabber), "Update")]
internal static class GrabberPatch
{
    private static void Postfix(PhysGrabber __instance)
    {
        if (!__instance.isLocal) { return; }
        if (!__instance.grabbed) { return; }
        if (__instance.grabbedPhysGrabObject == null) { return; }
        if (!RepoThrowable_Fixed.RepoThrowable_Fixed.Instance.IsGameReady()) { return; }

        if (InputManager.instance.KeyDown(RepoThrowable_Fixed.RepoThrowable_Fixed.Instance.throwKey.inputKey))
        {
            var grabbedObj = __instance.grabbedPhysGrabObject;
            PhotonView pv = grabbedObj.GetComponent<PhotonView>();
            if (pv == null) { Debug.Log("Doesnt even have a photon view how did you grab this?"); return; }

            Vector3 forward = Camera.main.transform.forward;
            Vector3 right = Camera.main.transform.right;

            int viewID = pv.ViewID;
          
            // Send to master BEFORE releasing
            if (SemiFunc.IsMasterClientOrSingleplayer())
            {
                RepoThrowable_Fixed.RepoThrowable_Fixed.Instance.ApplyThrowObject(grabbedObj, forward, right);
                Debug.Log("Throwing object on the client bc its singleplayer or they are the master client");
            }
            else
            {
                object[] content = new object[]
                {
            viewID,
            forward,
            right
                };

                PhotonNetwork.RaiseEvent(
                    RepoThrowable_Fixed.RepoThrowable_Fixed.ThrowEventCode,
                    content,
                    new RaiseEventOptions
                    {
                        Receivers = ReceiverGroup.MasterClient
                    },
                    SendOptions.SendReliable
                );
            }

            // THEN release locally
            __instance.ReleaseObject(-1, 1f);
        }


    }
}
