using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    public class PistolInstaller : GameEntityInstaller
    {
        [SerializeField]
        private int _ammo;
        
        [SerializeField, Min(0)]
        private float _spreadAngle;
        
        [SerializeField]
        private Transform _firePoint;
        
        private readonly AttackInstaller _attackInstaller = new();
        
        [SerializeField]
        private Cooldown _cooldown;
        
        public override void Install(IGameEntity pistol)
        {
           _attackInstaller.Install(pistol);

           pistol.AddAmmo(new ReactiveVariable<float>(_ammo));

           pistol.GetAttackCommand()
               .AddCondition(_ => pistol.GetAmmo().Value > 0)
               .AddCondition(_ => _cooldown.IsCompleted())
               .AddAction(_ => pistol.GetAmmo().Value--)
               .AddAction(_ => _cooldown.ResetTime())
               .AddAction(look =>
               {
                   var bullet = GameContext.Instance.GetBulletPool().Rent();
                   bullet.GetRigidbody().position = _firePoint.position;
                   bullet.GetRigidbody().rotation = Quaternion.LookRotation(look).WithRandomSpread(_spreadAngle);
               });
           
           pistol.WhenTick(_cooldown.Tick);
        }
    }
}