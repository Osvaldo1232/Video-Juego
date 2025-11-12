using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private PlayerControls playerControls;
    public InputAction horizontalMovement;
    private void Awake(){
        playerControls = new PlayerControls();
        horizontalMovement = playerControls.InGame.HorizontalMovement;
        horizontalMovement.Enable();
    }
    private void OnDisable()
    {
        horizontalMovement.Disable();
    }
    
}
