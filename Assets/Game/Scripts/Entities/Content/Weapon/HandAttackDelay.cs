using Atomic.Elements;

namespace Game
{
    public class HandAttackDelay : IGameEntityInit, IGameEntityDispose
    {
        private DownTimer _hitDelay;

        public HandAttackDelay(DownTimer hitDelay)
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