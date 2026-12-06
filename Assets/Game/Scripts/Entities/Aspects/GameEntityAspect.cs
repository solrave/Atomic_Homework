using System;
using Atomic.Entities;

namespace Game
{
    [Serializable]
    public abstract class GameEntityAspect : IEntityAspect<IGameEntity>
    {
        public virtual void Apply(IGameEntity entity)
        {
            
        }

        public void Discard(IGameEntity entity)
        {
           
        }
    }
}