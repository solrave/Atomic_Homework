using System;
using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    public class AttackInstaller
    {
        public void Install(IGameEntity entity)
        {
            entity.AddAttackRequest(new Request<Vector3>());
            entity.AddAttackCommand(new Command<Vector3>());
            
            entity.AddBehaviour<AttackBehaviour>();
        }
    }
}