using System.Collections.Generic;
using Atomic.Elements;

namespace Game
{
    public class SpeedBoosterEffect : Effect
    {
        private IGameEntity _target;
        private Const<float> _speedRate;
        private IList<float> _myList;
        
        public SpeedBoosterEffect(SpeedBoosterConfig config, IGameEntity target) : base(config)
        {
            _target = target;
            _speedRate = config.SpeedRate;
            _target.GetSpeedMultiplier().Add(this, _speedRate);
        }

        protected override void OnComplete()
        {
            _target.GetSpeedMultiplier().Remove(this);
        }
    }
}