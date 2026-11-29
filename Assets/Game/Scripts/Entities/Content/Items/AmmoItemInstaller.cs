namespace Game
{
    public class AmmoItemInstaller : ItemInstaller
    {
        public override void Install(IGameEntity ammo)
        {
            base.Install(ammo);

            ammo.GetPickupCommand()
                .AddCondition(player => player.GetWeapon().Value.HasAmmo());
            
            ammo.GetPickupCommand()
                .AddAction(player => player.PickAmmo(ammo.GetAmount()));
        }
    }
}
