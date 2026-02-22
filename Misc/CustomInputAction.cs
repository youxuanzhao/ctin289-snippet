using UnityEngine;
using UnityEngine.InputSystem;

public class CustomInputAction : MonoBehaviour{
    private PlayerInput playerInput;
    private InputAction inputAction;

    void Start(){
        playerInput = GetComponent<PlayerInput>();
        inputAction = playerInput.actions["CustomAction"]; // Replace with your action name
    }

    void OnCustomAction(){
        //Do something
    }
}