using UnityEditor;
using UnityEngine;

public class PlayerStateMachine : MonoBehaviour
{
    public static PlayerStateMachine Instance { get; private set; }

    private PlayerState _state;

    public void ChangeState(PlayerState state)
    {
        _state = state;
    }

    public void Awake()
    {
        Instance = this;
    }

    public void Update()
    {
        _state.Update();
    }
}