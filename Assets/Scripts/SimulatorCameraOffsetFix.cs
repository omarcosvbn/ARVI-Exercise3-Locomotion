using UnityEngine;

namespace ARVI{
    // Put on the XR Origin's "Camera Offset" object.
    // Works around an XR Interaction Simulator (XRI 3.6) editor bug: on scene load it "restores"
    // the Camera Offset to world position (0,0,0), which teleports the camera to the world origin
    // whenever the XR Origin starts anywhere else. The simulator only exists in the Editor/desktop,
    // so this fix is Editor-only and does nothing on the Quest.
    public class SimulatorCameraOffsetFix : MonoBehaviour{
#if UNITY_EDITOR
        Vector3 startLocalPosition;

        void Awake(){
            startLocalPosition = transform.localPosition;
        }

        void Start(){
            transform.localPosition = startLocalPosition;
        }
#endif
    }
}
