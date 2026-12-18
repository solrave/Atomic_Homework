
using UnityEngine;

namespace Game
{
    public abstract class Effect
    {
        public bool IsActive => _currentTime > 0;

        public bool IsCompleted => _currentTime <= 0;
        
        private float _currentTime;

        protected Effect(EffectConfig config)
        {
            _currentTime = config.Duration;
        }

        public void Update(float deltaTime)
        {
            if (IsCompleted)
                return;
            
            this.OnUpdate();
            _currentTime = Mathf.Max(0, _currentTime - deltaTime);
            
            if (IsCompleted) 
                this.OnComplete();
        }

        public bool Cancel()
        {
            if (this.IsCompleted)
                return false;

            _currentTime = 0;
            this.OnComplete();
            return true;
        }

        protected virtual void OnUpdate()
        {
        }
        
        protected abstract void OnComplete();
    }
}