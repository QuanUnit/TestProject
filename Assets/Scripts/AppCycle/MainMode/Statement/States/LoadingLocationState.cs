using QCore.StateMachine.States;

namespace AppCycle.MainMode.Statement.States
{
    public class LoadingLocationState : State
    {
        public override void Enter()
        {
            StateMachine.EnterState<PlayingState>();
        }
    }
}