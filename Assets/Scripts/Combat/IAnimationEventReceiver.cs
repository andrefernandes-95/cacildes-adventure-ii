namespace AF
{
    public interface IAnimationEventReceiver
    {
        void OpenHitbox();

        void CloseHitbox();

        void EnableRootMotion();

        void DisableRootMotion();
    }
}
