using Atomic.Elements;
using Atomic.Entities;

namespace Game
{
    public class ItemPickupBehaviour : IGameEntityInit, IGameEntityTick
    {
        private IGameEntity _item;
        private IRequest<IGameEntity> _request;
        private ICommand<IGameEntity> _command;
        
        public void Init(IGameEntity item)
        {
            _item = item;
            _request = _item.GetPickupRequest();
            _command = _item.GetPickupCommand();
        }

        public void Tick(IGameEntity item, float deltaTime)
        {
            if (_request.Consume(out var player))
                _command.Invoke(player);
        }
    }
}