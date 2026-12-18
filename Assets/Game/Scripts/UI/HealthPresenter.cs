using Atomic.Elements;

namespace Game.UI
{
    public class HealthPresenter : IGameUIInit, IGameUIDispose
    {
        private IGameEntity _player;
        private StatView _healthView;
        
        public void Init(IGameUI gameUI)
        {
            _player = GameContext.Instance.GetPlayer();
            _healthView = gameUI.GetHealthView();
            _healthView.SetVisible(true);
            
            _player.GetCurrentHealth().Observe(this.DisplayHealth);
        }

        public void Dispose(IGameUI entity) => _player.GetCurrentHealth()
            .Unsubscribe(this.DisplayHealth);

        private void DisplayHealth(float health) => _healthView.SetText(health.ToString());
    }
}