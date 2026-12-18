using UnityEngine;

namespace Game.UI
{
    public class CharacterFireController : MonoBehaviour
    {
        [SerializeField]
        private GameEntity _character;
        
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space)) //Fire
                _character.GetAttackRequest().Invoke(_character.GetLookDirection().Value);
        }
    }
}