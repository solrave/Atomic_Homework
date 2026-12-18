using System.Collections.Generic;
using Atomic.Elements;
using Atomic.Entities;

namespace Game
{
    public class BulletPool : SceneEntityPool<GameEntity>
    {
        private Dictionary<GameEntity, Subscription> _subscriptions = new();
        
        protected override void OnCreate(GameEntity bullet)
        {
            base.OnCreate(bullet);
            var subscription = bullet.GetDespawnEvent().Subscribe(() => Return(bullet));
            _subscriptions.Add(bullet,subscription);
        }

        protected override void OnDispose(GameEntity bullet)
        {
            base.OnDispose(bullet);
            
            if (_subscriptions.Remove(bullet, out var subscription))
                subscription.Dispose();
        }

        protected override void OnRent(GameEntity bullet)
        {
            base.OnRent(bullet);
            bullet.GetLifeTime().Restart();
        }
    }
}
