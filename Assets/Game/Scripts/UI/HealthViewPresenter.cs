using Atomic.Elements;

namespace Game.UI
{
    public class HealthViewPresenter : IGameUIInit, IGameUIDispose
    {
        private IGameEntity _player;
        private StatView _healthView;
        
        private readonly DisposableComposite _disposeBag = new();
        
        public void Init(IGameUI gameUI)
        {
            _player = GameContext.Instance.GetPlayer();
            
            _healthView = gameUI.GetHealthView();
            _healthView.SetVisible(true);
            _healthView.SetText(_player.GetCurrentHealth().Value.ToString());
            
            _player.GetCurrentHealth().Subscribe(this.DisplayHealth).AddTo(_disposeBag);
        }

        public void Dispose(IGameUI entity)
        {
           _disposeBag.Dispose();
        }
        
        private void DisplayHealth(float health)
        {
            _healthView.SetText(health.ToString());
        }
    }
}