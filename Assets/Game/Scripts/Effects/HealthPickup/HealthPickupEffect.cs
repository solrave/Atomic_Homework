using Atomic.Elements;

namespace Game.Scripts.Effects.HealthPickup
{
    public class HealthPickupEffect : Effect
    {
        private IGameEntity _target;
        private Const<int> _healthAmount;
        
        public HealthPickupEffect(HealthPickupConfig config, IGameEntity target) : base(config)
        {
            _target = target;
            _healthAmount = config.HealthAmount;
            _target.PickHealth(_healthAmount);
        }

        protected override void OnComplete()
        {
            
        }
    }
}