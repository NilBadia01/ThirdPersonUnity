using System;
using UnityEngine;

public class CameraScript : MonoBehaviour
{
    [SerializeField] private GameObject target;
    [SerializeField] private float speed = 4f;
    [SerializeField] private float maxDistance = 3f;  
    [SerializeField] private float minDistance = 1f;
    [SerializeField] private float offset = 2f;  
    [SerializeField] private float sphereCastRadius = .5f;
    [SerializeField] private float sphereCastMaxLength = 1f;
    [SerializeField] private LayerMask walls;

    private Vector3 cachedPosition;
    //Vector2 mouseInput = Mouse.current.delta.ReadValue();
    private void LateUpdate()
    {
        transform.LookAt(target.transform.position);
        transform.rotation *= Quaternion.Euler(0f, offset, 0f);

        Vector3 targetPosition = target.transform.position;

        if (Vector3.Distance(transform.position, target.transform.position) > maxDistance)
        {
            Vector3 direction = (transform.position - target.transform.position).normalized;
            Vector3 newPosition = targetPosition + (direction * maxDistance);

            transform.position = Vector3.Lerp(transform.position, newPosition, speed * Time.deltaTime);
        }

        Vector3 cameraOffset = transform.position - targetPosition;
        float distance = cameraOffset.magnitude;
        
        if (distance > 0.001f)
        {
            Vector3 direction = cameraOffset.normalized;    
            if (Physics.SphereCast(targetPosition, sphereCastRadius, direction, out RaycastHit hit, distance, walls))
            {
                transform.position = targetPosition + (direction * hit.distance);
            }
        }


    }

}