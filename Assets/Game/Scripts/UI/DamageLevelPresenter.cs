using Atomic.Elements;
using Cysharp.Threading.Tasks;

namespace Game.UI
{
    public class DamageLevelPresenter : IGameUIInit, IGameUIDispose
    {
        private IGameEntity _player;
        private DamageLevelView _damageLevelView;
        private readonly DisposableComposite _disposeBag = new();
        
        public void Init(IGameUI gameUI)
        {
            _player = GameContext.Instance.GetPlayer();
            _damageLevelView = gameUI.GetDamageLevelView();
            _player.GetTakeDamageCommand().Subscribe(this.DisplayDamage).AddTo(_disposeBag);
        }

        public void Dispose(IGameUI entity)
        {
            _disposeBag.Dispose();
        }
        
        private void DisplayDamage(float damage)
        {
            _damageLevelView.TakeDamage(damage);
            var maxHealth = _player.GetMaxHealth().Value;
            var currentHealth = _player.GetCurrentHealth().Value;
            var percent = currentHealth / maxHealth;
            _damageLevelView.ChangePercent(percent);
        }
    }
}