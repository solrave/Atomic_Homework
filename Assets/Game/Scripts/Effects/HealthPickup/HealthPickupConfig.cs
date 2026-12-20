using Atomic.Elements;
using UnityEngine;

namespace Game.Scripts.Effects.HealthPickup
{
    [CreateAssetMenu(fileName = "HealthPickup", menuName = "Game/Effects/new HealthPickupConfig")]
    public class HealthPickupConfig : EffectConfig
    {
        [field: SerializeField]
        public Const<int> HealthAmount { get; private set; }
        
        public override bool CanApply(IGameEntity target)
        {
            return target.HasAliveTag()
                   && target.GetCurrentHealth().Value < target.GetMaxHealth().Value;
        }

        protected override Effect Create(IGameEntity target)
        {
            return new HealthPickupEffect(this, target);
        }
    }
}