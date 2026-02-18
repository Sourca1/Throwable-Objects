using ExitGames.Client.Photon;
using HarmonyLib;
using Photon.Pun;
using Photon.Realtime;
using REPOLib.Modules;
using UnityEngine;

[HarmonyPatch(typeof(PhysGrabber), "Update")]
internal static class GrabberPatch
{

    private static void Postfix(PhysGrabber __instance)
    {

        if (!__instance.isLocal) { return; }
        if (!__instance.grabbed) { return; }
        if (__instance.grabbedPhysGrabObject == null) { return; }
        if (!ThrowableObjects.ThrowableObjects.Instance.IsGameReady()) { return; }

        if (SemiFunc.InputDown(ThrowableObjects.ThrowableObjects.Instance.throwKey.inputKey))
        {
            var grabbedObj = __instance.grabbedPhysGrabObject;
            PhotonView pv = grabbedObj.GetComponent<PhotonView>();
            if (pv == null) return;

            Vector3 forward = Camera.main.transform.forward;
            Vector3 right = Camera.main.transform.right;

            int viewID = pv.ViewID;
            __instance.ReleaseObject(-1, 1f);
            __instance.grabbed = false;
            __instance.grabbedPhysGrabObject = null;
           
            if (SemiFunc.IsMasterClientOrSingleplayer())
            {
                ThrowableObjects.ThrowableObjects.Instance.ApplyThrowObject(grabbedObj, forward, right);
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
                    ThrowableObjects.ThrowableObjects.ThrowEventCode,
                    content,
                    new RaiseEventOptions { Receivers = ReceiverGroup.MasterClient },
                    SendOptions.SendReliable
                );
               
            }
        }



    }
}
