using Atomic.Elements;
using UnityEngine;

namespace Game
{
    [CreateAssetMenu(fileName = "SpeedBooster", menuName = "Game/Effects/new SpeedBoosterConfig")]
    public sealed class SpeedBoosterConfig : EffectConfig
    {
        [field: SerializeField]
        public Const<float> SpeedRate { get; private set; }
        
        public override bool CanApply(IGameEntity target)
        {
            return target.HasSpeedMultiplier() && Duration.Value > 0;
        }

        protected override Effect Create(IGameEntity target)
        {
            return new SpeedBoosterEffect(this, target);
        }
    }
}