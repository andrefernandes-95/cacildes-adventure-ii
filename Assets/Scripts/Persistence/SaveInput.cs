using UnityEngine;
using UnityEngine.InputSystem;

namespace AF
{
    public sealed class SaveInput : MonoBehaviour
    {
        [SerializeField] InputActionReference saveInput;
        [SerializeField] InputActionReference loadInput;

        void OnEnable()
        {
            saveInput.action.performed += OnSave;
            loadInput.action.performed += OnLoad;
        }

        void OnDisable()
        {
            saveInput.action.performed -= OnSave;
            loadInput.action.performed -= OnLoad;
        }

        void OnSave(InputAction.CallbackContext ctx)
        {
            if (ctx.performed)
            {
                SaveManager.Instance.SaveGame();
            }
        }

        void OnLoad(InputAction.CallbackContext ctx)
        {
            if (ctx.performed)
            {
                SaveManager.Instance.LoadGame();
            }
        }
    }
}