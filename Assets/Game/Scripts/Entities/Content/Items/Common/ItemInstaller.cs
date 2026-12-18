using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    public class ItemInstaller : GameEntityInstaller
    {
        [Header("Amount")]
        [SerializeField] 
        private int _amount;
        
        private DisposableComposite _disposables = new();
        
        public override void Install(IGameEntity item)
        {
            item.AddPickupTag();
            item.AddAmount(_amount);
            
            item.AddPickupCommand(new Command<IGameEntity>());
            
            item.GetPickupCommand().Subscribe(_ 
                => {gameObject.GetComponent<Collider>().enabled = false; 
                SceneEntity.Destroy(item, 0.3f);}).AddTo(_disposables);
        }
        
        public override void Uninstall(IGameEntity item)
        {
            _disposables.Dispose();
        }
    }
}