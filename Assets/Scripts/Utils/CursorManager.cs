using UnityEngine;

namespace AF
{
    public sealed class CursorManager : MonoBehaviour
    {
        [SerializeField] bool hideCursorOnStart = true;

        void Start()
        {
            if (hideCursorOnStart)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }
}