using Atomic.Elements;

namespace Game.UI
{
    public class AmmoPresenter : IGameUIInit, IGameUIDispose
    {
        private StatView _ammoCountView;
        private IGameEntity _player;
        
        public void Init(IGameUI gameUI)
        {
            _player = GameContext.Instance.GetPlayer();
            _ammoCountView = gameUI.GetAmmoView();
            _player.GetWeapon().Value.GetAmmo().Observe(this.DisplayAmmo);
            
            _ammoCountView.SetVisible(true);
        }
        
        public void Dispose(IGameUI entity) => _player.GetWeapon().Value.GetAmmo()
            .Unsubscribe(this.DisplayAmmo);

        private void DisplayAmmo(float ammo) => _ammoCountView.SetText(ammo.ToString());
    }
}