using _Project.Core.StateMachine.Base;
using _Project.Core.StateMachine.Interfaces;
using UnityEngine;

namespace _Project.Core.StateMachine.States
{
    public class PauseState : State, IEnterState
    {
        public void Enter()
        {
            Time.timeScale = 0;
        }

        public override void Exit()
        {
            Time.timeScale = 1;
        }
    }
}