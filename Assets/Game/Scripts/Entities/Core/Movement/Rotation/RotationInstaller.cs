using System;
using Atomic.Elements;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    [Serializable]
    public class RotationInstaller : IEntityInstaller<IGameEntity>
    {
        [SerializeField]
        private float _rotationSpeed;
        
        public void Install(IGameEntity entity)
        {
            entity.AddRotationSpeed(new Variable<float>(_rotationSpeed));
            entity.AddLookDirection(new Variable<Vector3>(Vector3.zero));
            
            entity.AddBehaviour<LookBehaviour>();
        }
    }
}