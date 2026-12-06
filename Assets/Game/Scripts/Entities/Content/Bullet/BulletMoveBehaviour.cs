using UnityEngine;

namespace Game
{
    public class BulletMoveBehaviour : IGameEntityTick
    {
       public void Tick(IGameEntity bullet, float deltaTime)
        {
            var direction = bullet.GetTransform().rotation * Vector3.forward;
            bullet.CheckHit(direction, deltaTime);
            bullet.TransformMoveStep(direction, deltaTime);
        }
    }
}