using System.Collections.Generic;

namespace Game
{
    public class EffectRunner : IGameEntityInit, IGameEntityTick
    {
        private IList<Effect> _effects;
        
        public void Init(IGameEntity entity)
        {
            _effects = entity.GetEffects();
        }

        public void Tick(IGameEntity entity, float deltaTime)
        {
            for (int i = _effects.Count - 1; i >= 0; i--)
            {
                var effect = _effects[i];
                effect.Update(deltaTime);
                
                if (effect.IsCompleted)
                    _effects.Remove(effect);
            }
        }
    }
}