using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance { get { return _instance; } }
    private static InputManager _instance;

    public Vector2 LeftStick { get { return Instance._leftStick; } }
    [SerializeField] private Vector2 _leftStick;

    public bool ButtonS { get { return Instance._buttonS; } }
    [SerializeField] private bool _buttonS;


    //----------------------------------------------- Unity Callbacks ------------------------------------------------//

    public void Awake()
    {
        _instance = this;
    }

    public void OnJump(InputValue input)
    {
        Instance._buttonS = input.isPressed;
    }

    public void OnMove(InputValue input)
    {
        Instance._leftStick = input.Get<Vector2>();
    }
}
