namespace CongQuaExpress.Core
{
    /// <summary>Owner checks shared by <see cref="InputLock"/> and <see cref="GameState"/>.</summary>
    internal static class OwnerUtility
    {
        /// <summary>True for a Unity object that has been destroyed (Unity's overloaded == null), false otherwise.</summary>
        internal static bool IsDestroyed(object owner) => owner is UnityEngine.Object unityObject && unityObject == null;

        internal static string Describe(object owner)
        {
            if (owner == null)
            {
                return "null";
            }

            if (owner is UnityEngine.Object unityObject)
            {
                return unityObject == null
                    ? $"{owner.GetType().Name} (destroyed)"
                    : $"{owner.GetType().Name} '{unityObject.name}'";
            }

            return owner.GetType().Name;
        }
    }
}
