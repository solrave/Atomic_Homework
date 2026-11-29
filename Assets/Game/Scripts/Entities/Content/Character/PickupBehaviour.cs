using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Game
{
    public class PickupBehaviour : IGameEntityInit, IGameEntityDispose
    {
        private IGameEntity _character;
        private TriggerEvents _trigger;
        
        public void Init(IGameEntity entity)
        {
            _character = entity;
            _trigger = entity.GetTrigger();
            _trigger.OnEntered += this.OnTriggered;
        }
        
        public void Dispose(IGameEntity entity)
        {
            _trigger.OnEntered -= this.OnTriggered;
        }

        private void OnTriggered(Collider obj)
        {
            if (!obj.TryGetGameEntity(out var item)) return;
            if (!item.HasPickupTag()) return;
            
            item.GetPickupRequest().Invoke(_character);
        }
    }
}