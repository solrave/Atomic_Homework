using System;
using Atomic.Elements;
using Atomic.Entities;

namespace Game
{
    public class BulletPool : SceneEntityPool<GameEntity>
    {
        private Subscription _subscription;
        
        protected override void OnCreate(GameEntity entity)
        {
            base.OnCreate(entity);
            _subscription = entity.GetDespawnEvent().Subscribe(() => Return(entity));
        }

        protected override void OnDispose(GameEntity entity)
        {
            base.OnDispose(entity);
            _subscription.Dispose();
        }

        protected override void OnRent(GameEntity entity)
        {
            base.OnRent(entity);
            entity.AddMoveableTag();
            entity.GetLifeTime().Restart();
        }
    }
}
