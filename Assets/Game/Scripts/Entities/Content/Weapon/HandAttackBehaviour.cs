using Atomic.Elements;
using Atomic.Entities;

namespace Game
{
    public class HandAttackBehaviour : IGameEntityInit, IGameEntityDispose
    {
        private DownTimer _hitDelay;

        public HandAttackBehaviour(DownTimer hitDelay)
        {
            _hitDelay = hitDelay;
        }
        
        public void Init(IGameEntity hand)
        {
            _hitDelay.OnCompleted += hand.ApplyHit;
        }
        
        public void Dispose(IGameEntity hand)
        {
            _hitDelay.OnCompleted -= hand.ApplyHit;
        }
    }
}