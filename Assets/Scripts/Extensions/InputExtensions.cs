using UnityEngine.InputSystem;

namespace Extensions
{
    public static class InputExtensions
    {
        public static string GetButtonDisplayName(this InputAction action)
        {
            if (action == null || action.bindings.Count == 0)
                return "Not Bound";
        
            foreach (var binding in action.bindings)
            {
                if (!string.IsNullOrEmpty(binding.effectivePath))
                {
                    string displayName = InputControlPath.ToHumanReadableString(
                        binding.effectivePath,
                        InputControlPath.HumanReadableStringOptions.OmitDevice);
                
                    return displayName;
                }
            }
        
            return "Not Bound";
        }
    }
}