using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    public class ItemInstaller : GameEntityInstaller
    {
        [SerializeField] 
        private TriggerEvents _trigger;
        
        [Header("Amount")]
        [SerializeField] 
        private int _amount;
        
        private DisposableComposite _disposables = new();
        
        public override void Install(IGameEntity item)
        {
            item.AddPickupTag();
            item.AddTrigger(_trigger);
            item.AddAmount(_amount);
            
            item.AddPickupRequest(new Request<IGameEntity>());
            item.AddPickupCommand(new Command<IGameEntity>());
            
            item.GetPickupCommand().Subscribe(_ 
                => {gameObject.GetComponent<Collider>().enabled = false; 
                SceneEntity.Destroy(item, 0.3f);}).AddTo(_disposables);
            
            item.AddBehaviour<ItemPickupBehaviour>();
        }
        
        public override void Uninstall(IGameEntity item)
        {
            _disposables.Dispose();
        }
    }
}