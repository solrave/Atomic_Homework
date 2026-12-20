using Atomic.Elements;

namespace Game
{
    public class AmmoPickupEffect : Effect
    {
        private IGameEntity _target;
        private Const<int> _ammoQuantity;
        
        public AmmoPickupEffect(AmmoPickupConfig config, IGameEntity target) : base(config)
        {
            _target = target;
            _ammoQuantity = config.AmmoQuantity;
            _target.PickAmmo(_ammoQuantity);
        }

        protected override void OnComplete()
        {
            
        }
    }
}