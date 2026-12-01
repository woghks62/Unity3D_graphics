using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] private InputActionReference _switchCamAction;
    // 구버전 : CinemachineVirtualCamera
    [SerializeField] private CinemachineCamera _camera;

    private void OnEnable()
    {
        ActiveInputActions();
        BindInputEvents();
    }

    private void OnDisable()
    {
        UnbindInputEvents();
        DeactiveInputActions();
    }

    private void BindInputEvents()
    {
        _switchCamAction.action.performed += HandleCameraPriority;
    }

    private void UnbindInputEvents()
    {
        _switchCamAction.action.performed -= HandleCameraPriority;
    }

    private void ActiveInputActions()
    {
        _switchCamAction.action.Enable();
    }

    private void DeactiveInputActions()
    {
        _switchCamAction.action.Disable();
    }
    
    private void HandleCameraPriority(InputAction.CallbackContext ctx)
    {
        if (_camera.Priority == 0)
        {
            _camera.Priority = 2;
        }
        else if (_camera.Priority == 2)
        {
            _camera.Priority = 0;
        }
    }
}
