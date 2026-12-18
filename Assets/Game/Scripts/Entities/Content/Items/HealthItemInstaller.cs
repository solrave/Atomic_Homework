namespace Game
{
    public class HealthItemInstaller : ItemInstaller
    {
        public override void Install(IGameEntity health)
        {
            base.Install(health);

            health.GetPickupCommand()
                .AddCondition(player => player.CanHeal())
                .AddAction(player => player.PickHealth(health.GetAmount()));
        }
    }
}
