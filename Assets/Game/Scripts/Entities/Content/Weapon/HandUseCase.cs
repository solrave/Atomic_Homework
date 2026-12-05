using UnityEngine;

namespace Game
{
    public static class HandUseCase
    {
        public static void ApplyHit(this IGameEntity hand, Vector3 direction)
        {
            var radius = hand.GetSphereCastRadius().Value;
            var distance = hand.GetSphereCastDistance().Value;
            var mask = hand.GetLayerMask().Value;
            var origin = hand.GetPosition().Value;

            Debug.DrawRay(origin, direction * distance, Color.red, 1f);
            if(!Physics.SphereCast(origin, radius, direction, out var hit, distance, mask))
                return;
            
            if (!hit.collider.TryGetGameEntity(out var target))
                return;

            if (!target.HasAliveTag()) return;

            target.GetTakeDamageRequest().Invoke(hand.GetDamage().Value);
        }
    }
}