using Atomic.Entities;
using UnityEngine;

namespace Game
{
    public static class MoveUseCase
    {
        public static void MoveStep(this IGameEntity entity, Vector3 direction, float deltaTime)
        {
            if (entity.HasPlayerTag())
            {
                entity.RigidbodyMoveStep(direction, entity.GetRigidbody(),
                    entity.GetMoveSpeed().Value * entity.GetSpeedMultiplier().Value, deltaTime);
            }
            else
            {
                entity.RigidbodyMoveStep(direction, entity.GetRigidbody(),
                    entity.GetMoveSpeed().Value, deltaTime);
            }
        }
        
        public static void RigidbodyMoveStep(this IGameEntity entity, Vector3 direction,
            Rigidbody body, float speed, float deltaTime)
        {
            body.MovePosition
                    (body.position + direction * (speed * deltaTime));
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