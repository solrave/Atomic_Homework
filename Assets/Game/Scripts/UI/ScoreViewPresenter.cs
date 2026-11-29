using Atomic.Elements;

namespace Game.UI
{
    public class ScoreViewPresenter : IGameUIInit, IGameUIDispose
    {
        private IGameEntity _player;
        private StatView _scoreView;
        private IReactiveVariable<int> _score;
        private readonly DisposableComposite _disposeBag = new();
        
        public void Init(IGameUI gameUI)
        {
            _player = GameContext.Instance.GetPlayer();
            _scoreView = gameUI.GetScoreView();
            
            _score = GameContext.Instance.GetScore();
            _score.Subscribe(this.SetScore).AddTo(_disposeBag);
            
            _scoreView.SetVisible(true);
            _scoreView.SetText(_score.Value.ToString());
        }
        
        public void Dispose(IGameUI entity)
        {
            _disposeBag.Dispose();
        }

        private void SetScore(int score)
        {
            _scoreView.SetText(score.ToString());
        }
    }
}