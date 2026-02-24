using Unity.Cinemachine;
using UnityEngine;
using Zenject;

public class CinemachineCameraController : ICameraController
{
    private CinemachineCamera _virtualCamera;
    private Transform _target;
    private float _initialX;

    [Inject]
    public void Construct(CinemachineCamera virtualCamera)
    {
        _virtualCamera = virtualCamera;
        _initialX = virtualCamera.transform.position.x;
    }

    public void SetTarget(Transform target)
    {
        _target = target;

        var composer = _virtualCamera.GetComponent<CinemachinePositionComposer>();
        if (composer != null)
        {
            composer.TargetOffset = new Vector3(0, 2, 0);
        }

        _virtualCamera.Follow = target;
    }
}