using Atomic.Entities;
using UnityEngine;

namespace Game.UI
{
    public sealed class GameUIInstaller : SceneEntityInstaller<IGameUI>
    {
        [SerializeField]
        private DamageLevelView _damageLevelView;

        [SerializeField]
        private StatView _healthView;
        
        [SerializeField]
        private StatView _ammoView;
        
        [SerializeField]
        private StatView _scoreView;
        
        public override void Install(IGameUI ui)
        {
            ui.AddDamageLevelView(_damageLevelView);
            ui.AddHealthView(_healthView);
            ui.AddScoreView(_scoreView);
            ui.AddAmmoView(_ammoView);
            ui.AddBehaviour<ScoreViewPresenter>();
            ui.AddBehaviour<AmmoViewPresenter>();
            ui.AddBehaviour<HealthViewPresenter>();
            ui.AddBehaviour<DamageLevelPresenter>();
        }
    }
}