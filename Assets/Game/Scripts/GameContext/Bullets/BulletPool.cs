using System;
using Atomic.Elements;
using Atomic.Entities;

namespace Game
{
    public class BulletPool : SceneEntityPool<GameEntity>
    {
        private Subscription _subscription;
        
        protected override void OnCreate(GameEntity bullet)
        {
            base.OnCreate(bullet);
            _subscription = bullet.GetDespawnEvent().Subscribe(() => Return(bullet));
        }

        protected override void OnDispose(GameEntity bullet)
        {
            base.OnDispose(bullet);
            _subscription.Dispose();
        }

        protected override void OnRent(GameEntity bullet)
        {
            base.OnRent(bullet);
            bullet.GetLifeTime().Restart();
        }
    }
}
