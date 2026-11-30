using UnityEngine;

public class CameraTargetController : MonoBehaviour
{
    public static CameraTargetController Instance { get; private set; }

    public Transform Target { get { return _target; } }
    [SerializeField] private Transform _target;

    //private float _lockHeight;
    //private bool _locked;

    public void Awake()
    {
        Instance = this;
        //Instance._locked = false;
    }

    public void LateUpdate()
    {
        transform.position = Instance.Target.position;
    }
}