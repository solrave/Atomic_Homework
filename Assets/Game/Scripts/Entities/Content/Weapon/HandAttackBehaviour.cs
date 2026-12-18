using Atomic.Elements;
using UnityEngine;

namespace Game
{
    public class HandAttackBehaviour : IGameEntityInit, IGameEntityTick, IGameEntityDispose
    {
        private IRequest<Vector3> _request;
        private ICommand<Vector3> _command;
        private DownTimer _delay;
        private IGameEntity _hand;
        
        public void Init(IGameEntity hand)
        {
            _hand = hand;
            _delay = hand.GetHitDelay();
            _request = hand.GetAttackRequest();
            _command = hand.GetAttackCommand();
            _delay.OnCompleted += this.OnCompleted;
        }
        
        private void OnCompleted() => _command.Invoke(_hand.GetTransform().forward);
        
        public void Tick(IGameEntity hand, float deltaTime)
        {
            _delay.Tick(deltaTime);

            if (!_request.Consume(out var direction) || _delay.IsStarted())
                return;                                  

            if (!_command.CanInvoke(direction))
                return;

            _delay.Start();
        }

        public void Dispose(IGameEntity hand) => _delay.OnCompleted -= this.OnCompleted;
    }
}