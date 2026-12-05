using Atomic.Elements;
using UnityEngine;

namespace Game
{
    public class HandAttackBehaviour : IGameEntityInit, IGameEntityTick, IGameEntityDispose
    {
        private IRequest<Vector3> _request;
        private ICommand<Vector3> _command;
        private readonly DownTimer _delay;
        private IEvent _attackStarted;
        private IGameEntity _hand;

        public HandAttackBehaviour(DownTimer delay)
        {
            _delay = delay;
        }
        
        public void Init(IGameEntity hand)
        {
            _hand = hand;
            _request = hand.GetAttackRequest();
            _command = hand.GetAttackCommand();
            _delay.OnCompleted += this.OnCompleted;
            _attackStarted = hand.GetAttackStartedEvent();
        }
        
        private void OnCompleted() => _command.Invoke(_hand.GetTransform().forward);
        
        public void Tick(IGameEntity hand, float deltaTime)
        {
            _delay.Tick(deltaTime);

            if (!_request.Consume(out var direction) || _delay.IsStarted())
                return;                                  

            if (!_command.CanInvoke(direction))
                return;

            _attackStarted.Invoke();
            _delay.Start();
        }

        public void Dispose(IGameEntity hand)
        {
            _delay.OnCompleted -= this.OnCompleted;
        }
    }
}