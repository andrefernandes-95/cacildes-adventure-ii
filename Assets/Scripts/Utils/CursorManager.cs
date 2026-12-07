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
                HideCursor();
            }
        }

        public void ShowCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void HideCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
