using UnityEngine;

namespace Game
{
    public sealed class EffectPickup : MonoBehaviour, IPickup
    {
        [SerializeField] private EffectConfig _config;
        [SerializeField] private Collider _collider;
        [SerializeField] private GameObject _view;
        [SerializeField] private ParticleSystem _vfx;
        [SerializeField] private AudioClip _sound;
        

        public bool TryPickup(IGameEntity picker)
        {
            if (!picker.ApplyEffect(_config))
                return false;

            _collider.enabled = false;
            _view.SetActive(false);
            _vfx.Play();
            AudioSource.PlayClipAtPoint(_sound, transform.position);
            Destroy(gameObject, _vfx.main.duration);
            return true;
        }
    }
}
