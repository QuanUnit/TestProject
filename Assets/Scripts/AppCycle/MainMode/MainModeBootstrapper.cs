using AppCycle.MainMode.Statement;
using AppCycle.MainMode.Statement.States;
using UnityEngine;
using Zenject;

namespace AppCycle.MainMode
{
    public class MainModeBootstrapper : MonoBehaviour
    {
        [Inject] private MainModeStateMachine _stateMachine;

        private void Start()
        {
            _stateMachine.EnterFirstState();
        }

        private void OnDestroy()
        {
            _stateMachine.EnterState<CleaningState>();
            _stateMachine.Dispose();
        }
    }
}