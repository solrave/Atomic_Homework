using UnityEngine;

namespace Game
{
    public static class MoveUseCase
    {
        public static void RigidbodyMoveStep(this IGameEntity entity, Vector3 direction, float deltaTime)
        {
            var speed = entity.GetMoveSpeed().Value;
            var speedMultiplier = entity.GetSpeedMultiplier().Value;
            var body = entity.GetRigidbody();
            
            body.MovePosition
                (body.position + direction * (speed * speedMultiplier * deltaTime));
        }

        public static bool IsMoving(this IGameEntity entity)
        {
            return  Time.time - entity.GetMoveTime().Value <= entity.GetMoveDuration().Value;
        }
        
        public static void TransformMoveStep(this IGameEntity entity, Vector3 direction, float deltaTime)
        {
            var body = entity.GetTransform().transform;
            var speed = entity.GetMoveSpeed().Value;
            body.Translate
                (direction * (speed * deltaTime), Space.World);
        }
    }
}