using System;
using UnityEngine;

namespace Game.UI
{
    public class CharacterFireController : MonoBehaviour
    {
        [SerializeField]
        private GameEntity _character;
        
        [SerializeField]
        private GameEntity _weapon;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space)) //Fire
                _weapon.GetAttackRequest().Invoke(_character.GetLookDirection().Value);
        }
    }
}