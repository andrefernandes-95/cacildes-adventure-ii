using UnityEngine;

namespace AF
{
    public static class Utils
    {
        public static Transform FindChildRecursive(Transform root, string targetName)
        {
            foreach (Transform child in root)
            {
                if (child.name.Equals(targetName))
                {
                    return child;
                }

                Transform result = FindChildRecursive(child, targetName);

                if (result != null)
                {
                    return result;
                }
            }

            return null;
        }
    }
}