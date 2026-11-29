namespace Game
{
    public static class HandUseCase
    {
        public static void ApplyHit(this IGameEntity hand)
        {
            foreach (var target in hand.GetTrigger().CurrentColliders)
            {
                if (target.TryGetGameEntity(out var targetEntity)
                    && targetEntity.HasPlayerTag() && targetEntity.IsAliveTarget())
                {
                    targetEntity.GetTakeDamageRequest().Invoke(hand.GetDamage().Value);
                }
            }
        }
    }
}