using Atomic.Elements;

namespace Game.UI
{
    public class AmmoViewPresenter : IGameUIInit, IGameUIDispose
    {
        private StatView _ammoCountView;
        private IGameEntity _player;
        private readonly DisposableComposite _disposeBag = new();
        
        public void Init(IGameUI gameUI)
        {
            _player = GameContext.Instance.GetPlayer();
            _ammoCountView = gameUI.GetAmmoView();
            
            _player.GetWeapon().Value.GetAmmo().Subscribe(this.DisplayAmmo).AddTo(_disposeBag);
            
            _ammoCountView.SetVisible(true);
            _ammoCountView.SetText(_player.GetWeapon().Value.GetAmmo().ToString());
        }
        
        public void Dispose(IGameUI entity)
        {
            _disposeBag.Dispose();
        }
        
        private void DisplayAmmo(float ammo)
        {
            _ammoCountView.SetText(ammo.ToString());
        }
    }
}