using Atomic.Elements;

namespace Game.UI
{
    public class DamageLevelPresenter : IGameUIInit, IGameUIDispose
    {
        private IGameEntity _player;
        private DamageLevelView _damageLevelView;
        
        public void Init(IGameUI gameUI)
        {
            _player = GameContext.Instance.GetPlayer();
            _damageLevelView = gameUI.GetDamageLevelView();
            _player.GetTakeDamageCommand().Subscribe(this.DisplayDamage);
        }

        public void Dispose(IGameUI entity) => _player.GetTakeDamageCommand()
            .Unsubscribe(this.DisplayDamage);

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