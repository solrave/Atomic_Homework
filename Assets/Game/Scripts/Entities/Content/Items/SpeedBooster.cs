using UnityEngine;

namespace Game
{
    public class SpeedBooster : MonoBehaviour
    {
        [SerializeField] private EffectConfig _config;
        [SerializeField] private ParticleSystem _vfx;

        private void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetGameEntity(out var entity)) 
                return;
            if (!entity.HasPlayerTag())
                return;
            if (!entity.CanApplyEffect(_config))
                return;
            
            entity.ApplyEffect(_config);
            _vfx.Play();
            GameObject.Destroy(this, _vfx.main.duration);
        }
    }
}