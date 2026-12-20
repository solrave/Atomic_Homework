using Atomic.Elements;
using UnityEngine;

namespace Game
{
    public class CharacterPickupBehaviour : IGameEntityInit, IGameEntityDispose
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
            if (!obj.TryGetComponent<IPickup>(out var pickup)) 
                return;
            
            pickup.TryPickup(_character);
        }
    }
}