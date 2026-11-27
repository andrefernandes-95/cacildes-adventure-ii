namespace AF
{
    public interface IEnemyBehaviour
    {
        bool CanRun
        {
            get;
        }

        void Tick(NavMeshMotor motor);

        void Exit();
    }
}
