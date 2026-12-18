using Atomic.Elements;
using Atomic.Entities;

namespace Game
{
    public class DamageStunBehaviour : IGameEntityInit, IGameEntityTick
    {
        private DownTimer _hitStun = new DownTimer(0.4f);
        
        public void Init(IGameEntity entity)
        {
            entity.GetTakeDamageCommand()
                .AddAction(_ => _hitStun.Start());
            
            entity.AddHitStunned(new InlineValue<bool>(() => _hitStun.IsStarted()));
        }

        public void Tick(IGameEntity entity, float deltaTime)
        {
            _hitStun.Tick(deltaTime);
        }
    }
}