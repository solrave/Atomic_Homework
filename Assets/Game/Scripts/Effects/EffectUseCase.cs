using UnityEngine;

namespace Game
{
    public static class EffectUseCase
    {
        public static bool CanApplyEffect(this IGameEntity entity, EffectConfig config) =>
            entity != null && config.CanApply(entity);

        public static bool ApplyEffect(this IGameEntity entity, EffectConfig config)
        {
            if (!config.Apply(entity, out var effect))
                return false;
                                    
            entity.GetEffects().Add(effect);
            return true;
        }

        public static bool DiscardEffect(this IGameEntity entity, Effect effect) =>
            entity.GetEffects().Remove(effect) && effect.Cancel();
    }
}