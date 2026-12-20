using Atomic.Elements;
using UnityEngine;

namespace Game{
    [CreateAssetMenu(fileName = "AmmoPickup", menuName = "Game/Effects/new AmmoPickupConfig")]
    public class AmmoPickupConfig : EffectConfig
    {
        [field: SerializeField]
        public Const<int> AmmoQuantity { get; private set; }
        
        public override bool CanApply(IGameEntity target)
        {
            return target.GetWeapon().Value.HasAmmo() 
                   && target.HasWeapon()
                   && target.HasAliveTag();
        }

        protected override Effect Create(IGameEntity target)
        {
            return new AmmoPickupEffect(this, target);
        }
    }
}