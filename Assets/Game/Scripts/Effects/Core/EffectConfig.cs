using Atomic.Elements;
using UnityEngine;

namespace Game
{
    public abstract class EffectConfig : ScriptableObject, IEffectConfig
    {
        [field: SerializeField]
        public Const<float> Duration { get; private set; }

        public bool Apply(IGameEntity target, out Effect effect)
        {
            effect = this.CanApply(target) ? this.Create(target) : null;
            return effect != null;
        }

        public abstract bool CanApply(IGameEntity target);
        protected abstract Effect Create(IGameEntity target);
    }
}