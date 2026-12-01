using UnityEngine;
using UnityEngine.Events;

namespace ARVI{
    // Turns objects on while the player's head is inside this box collider.
    // Checks the camera position each frame, so it works with teleporting (no physics trigger needed).
    [RequireComponent(typeof(BoxCollider))]
    public class RoomZone : MonoBehaviour{
        [SerializeField] Transform head;
        [SerializeField] GameObject[] enableWhileInside;
        [SerializeField] UnityEvent onEnter;
        [SerializeField] UnityEvent onExit;

        BoxCollider area;
        bool inside;

        void Awake(){
            area = GetComponent<BoxCollider>();
            area.isTrigger = true;
            if (head == null && Camera.main != null) head = Camera.main.transform;
            SetObjectsActive(false);
        }

        void Update(){
            if (head == null) return;

            Vector3 local = transform.InverseTransformPoint(head.position) - area.center;
            Vector3 half = area.size * 0.5f;
            bool nowInside = Mathf.Abs(local.x) <= half.x && Mathf.Abs(local.y) <= half.y && Mathf.Abs(local.z) <= half.z;
            if (nowInside == inside) return;

            inside = nowInside;
            SetObjectsActive(inside);
            if (inside) onEnter.Invoke();
            else onExit.Invoke();
        }

        void SetObjectsActive(bool active){
            for (int i = 0; i < enableWhileInside.Length; i++){
                if (enableWhileInside[i] != null) enableWhileInside[i].SetActive(active);
            }
        }
    }
}
