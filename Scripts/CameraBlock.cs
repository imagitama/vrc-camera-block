
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.Udon;
using VRC.SDK3.Rendering;

#pragma warning disable IDE0031

namespace CameraBlock
{
    public class CameraBlock : UdonSharpBehaviour
    {
        public Transform attachToHead;
        public float attachToHeadDistanceMeters = 1.5f;
        public Transform headSphere;
        public Transform cameraSphere;
        bool isCameraOpen = false;
        bool isVisible = false;

        void Start()
        {
            // UnityEngine.Debug.Log($"[CameraBlock] Start headSphere={headSphere} cameraSphere={cameraSphere} attachToHead=${attachToHead}");

            if (headSphere != null)
                headSphere.gameObject.SetActive(false);

            if (cameraSphere != null)
                cameraSphere.gameObject.SetActive(false);

            if (attachToHead != null)
                attachToHead.gameObject.SetActive(false);

            // UnityEngine.Debug.Log("[CameraBlock] Start.end");
        }

        int lastMask = -1;

        void Update()
        {
            VRCCameraSettings cam = VRCCameraSettings.PhotoCamera;

            if (cam == null || !cam.Active)
            {
                // lastMask = -1;
                if (isCameraOpen == true)
                {
                    // UnityEngine.Debug.Log("[CameraBlock] isCameraOpen=false");
                    HideWarning();
                }
                isCameraOpen = false;
            }
            else
            {
                if (isCameraOpen == false)
                {
                    // UnityEngine.Debug.Log("[CameraBlock] isCameraOpen=true");
                    ShowWarning();
                }
                isCameraOpen = true;

                // testing masking stuff:
                // int mask = cam.CullingMask;
                // if (mask != lastMask)
                // {
                //     lastMask = mask;
                //     Debug.Log("[CameraBlock] Photo cam mask: " + System.Convert.ToString(mask, 2));

                //     bool worldOff = (mask & ((1 << 0) | (1 << 11))) == 0;

                //     if (worldOff)
                //         Debug.Log("[CameraBlock] World layer is disabled");
                // }
            }
        }

        // runs after IK etc.
        public override void PostLateUpdate()
        {
            if (!isVisible) return;

            VRCPlayerApi.TrackingData head = Networking.LocalPlayer.GetTrackingData(VRCPlayerApi.TrackingDataType.Head);

            // UnityEngine.Debug.Log($"[CameraBlock] PostLateUpdate isVisible=true pos=${head.position} rot=${head.rotation}");

            if (headSphere != null)
                headSphere.transform.position = head.position;

            // TODO: verify the camera will always be available while isVisible=true
            if (cameraSphere != null)
                cameraSphere.transform.position = VRCCameraSettings.PhotoCamera.Position;

            if (attachToHead != null)
            {
                Vector3 target = head.position + head.rotation * Vector3.forward * attachToHeadDistanceMeters;
                attachToHead.position = Vector3.Lerp(attachToHead.position, target, 3f * Time.deltaTime);
                attachToHead.rotation = Quaternion.LookRotation(attachToHead.position - head.position);
            }
        }

        public void ShowWarning()
        {
            // UnityEngine.Debug.Log($"[CameraBlock] ShowWarning");

            if (attachToHead != null)
                attachToHead.gameObject.SetActive(true);

            if (headSphere != null)
                headSphere.gameObject.SetActive(true);

            if (cameraSphere != null)
                cameraSphere.gameObject.SetActive(true);

            isVisible = true;
        }

        public void HideWarning()
        {
            // UnityEngine.Debug.Log($"[CameraBlock] HideWarning");

            if (attachToHead != null)
                attachToHead.gameObject.SetActive(false);

            if (headSphere != null)
                headSphere.gameObject.SetActive(false);

            if (cameraSphere != null)
                cameraSphere.gameObject.SetActive(false);

            isVisible = false;
        }
    }
}