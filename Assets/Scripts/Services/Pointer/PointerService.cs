using UnityEngine;

namespace Services.Pointer
{
    public class PointerService : IPointerService
    {
        public void ChangePointerVisible(bool isVisible)
        {
            Cursor.visible = isVisible;
            Cursor.lockState = isVisible ? CursorLockMode.None : CursorLockMode.Locked;
        }
    }
}