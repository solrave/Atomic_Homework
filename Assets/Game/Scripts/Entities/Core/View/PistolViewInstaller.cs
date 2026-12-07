using Atomic.Elements;
using UnityEngine;

namespace Game
{
    public class PistolViewInstaller : GameEntityInstaller
    {
        [SerializeField] private ParticleSystem _fireEffect;
        [SerializeField] private AudioSource _audioSource;
        
        private DisposableComposite _disposables = new();

        public override void Install(IGameEntity pistol)
        {
            pistol.GetAttackCommand().Subscribe(_ => _fireEffect.Play()).AddTo(_disposables);
            pistol.GetAttackCommand().Subscribe(_ => _audioSource.Play()).AddTo(_disposables);
        }
        
        public override void Uninstall(IGameEntity entity)
        {
            _disposables.Dispose();
        }
    }
}