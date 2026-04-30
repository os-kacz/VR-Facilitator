using System;
using UnityEngine;

public class BodyFollow : MonoBehaviour
{
    public Transform playerTransform;
    public float turnSmoothness = 5f;
    public Vector3 offset = Vector3.zero;
    
    private void LateUpdate()
    {
        if (playerTransform == null) return;

        Vector3 targetPosition = playerTransform.position;
        
        targetPosition.y = transform.position.y;

        transform.position = targetPosition + offset;
        
        Vector3 lookDirection = playerTransform.forward;
        lookDirection.y = 0;
        
        if (lookDirection != Vector3.zero) 
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * turnSmoothness);
        }
    }
}
