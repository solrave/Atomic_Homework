using Atomic.Elements;
using UnityEngine;

namespace Game
{
    public class DamageViewInstaller : GameEntityInstaller
    {
        [SerializeField] private ParticleSystem _hitEffect;
        [SerializeField] private ParticleSystem _deathEffect;
        private readonly DisposableComposite _disposables = new();

        public override void Install(IGameEntity entity)
        {
            entity.GetTakeDamageCommand().Subscribe(_ 
                => _hitEffect.Play()).AddTo(_disposables);
            
            entity.GetCurrentHealth().Subscribe(currentHealth 
                    => { if (currentHealth <= 0) _deathEffect.Play();})
                .AddTo(_disposables);
        }
        
        public override void Uninstall(IGameEntity entity)
        {
            _disposables.Dispose();
        }
    }
}