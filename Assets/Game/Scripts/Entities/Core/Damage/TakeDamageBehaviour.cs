using Atomic.Elements;

namespace Game
{
    public class TakeDamageBehaviour : IGameEntityInit, IGameEntityTick
    {
        private IRequest<float> _request;
        private ICommand<float> _command;
        
        public void Init(IGameEntity entity)
        {
            _request = entity.GetTakeDamageRequest();
            _command = entity.GetTakeDamageCommand();
        }
        
        public void Tick(IGameEntity entity, float deltaTime)
        {
            if (_request.Consume(out float damage))
                _command.Invoke(damage);
        }
    }
}