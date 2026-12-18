using Atomic.Elements;

namespace Game.UI
{
    public class ScorePresenter : IGameUIInit, IGameUIDispose
    {
        private StatView _scoreView;
        private IReactiveVariable<int> _score;
        
        public void Init(IGameUI gameUI)
        {
            _score = GameContext.Instance.GetScore();
            _scoreView = gameUI.GetScoreView();
            
            _score.Observe(this.SetScore);
            _scoreView.SetVisible(true);
        }
        
        public void Dispose(IGameUI entity) => _score.Unsubscribe(this.SetScore);

        private void SetScore(int score) => _scoreView.SetText(score.ToString());
    }
}