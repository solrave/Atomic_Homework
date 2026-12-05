using Atomic.Elements;
using UnityEngine;

namespace Game
{
    public class ItemView : GameEntityInstaller
    {
        [Header("Pickup Visual")]
        [SerializeField] 
        private ParticleSystem _vfx;

        [Header("Pickup Sound")]
        [SerializeField] 
        private AudioSource _sfx;
        
        private DisposableComposite _disposables = new();

        public override void Install(IGameEntity item)
        {
            item.GetPickupCommand().Subscribe(_ 
                => AudioSource.PlayClipAtPoint(_sfx.clip, transform.position)).AddTo(_disposables);
            
            item.GetPickupCommand().Subscribe(_ 
                => { var vfx = Instantiate(_vfx,
                    new Vector3(transform.position.x, transform.position.y + 1, transform.position.z), transform.rotation);
                vfx.Play();}).AddTo(_disposables);
        }
        
        public override void Uninstall(IGameEntity item)
        {
            _disposables.Dispose();
        }
    }
}