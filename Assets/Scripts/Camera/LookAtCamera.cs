using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtCemera : MonoBehaviour
{
    private enum Mode
    {
        LookAt,
        LookAtInveted,
        CameraForward,
        CameraBackward,
    }

    [SerializeField] private Mode mode;

    private void LateUpdate()
    {
        switch (mode)
        {
            case Mode.LookAt:
                transform.LookAt(Camera.main.transform);
                break;
            case Mode.LookAtInveted:
                Vector3 dirFromCamera = transform.position - Camera.main.transform.position;
                transform.LookAt(dirFromCamera);
                break;    
            case Mode.CameraForward:
                transform.forward = Camera.main.transform.forward;
                break;
            case Mode.CameraBackward:
                transform.forward = -Camera.main.transform.forward;

                break;
        }
    }
}
