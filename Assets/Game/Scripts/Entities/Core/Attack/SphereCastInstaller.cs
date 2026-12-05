using System;
using Atomic.Entities;
using UnityEngine;

namespace Game
{
    [Serializable]
    public class SphereCastInstaller : IEntityInstaller<IGameEntity>
    {
        [Header("SphereCast Settings")] 
        
        [SerializeField]
        private float _sphereCastRadius;
        
        [SerializeField]
        private float _sphereCastDistance;

        [SerializeField]
        private LayerMask _layerMask;

        public void Install(IGameEntity entity)
        {
            entity.AddSphereCastRadius(_sphereCastRadius);
            entity.AddSphereCastDistance(_sphereCastDistance);
            entity.AddLayerMask(_layerMask);
        }
    }
}