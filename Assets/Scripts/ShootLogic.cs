using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms;

public class ShootLogic : MonoBehaviour 
{
    [SerializeField] private float rayDistance = 20f;
    [SerializeField] private GameObject realAim;
    [SerializeField] private GameObject bullet;
    [SerializeField] private float cooldown = 0.2f;
    private float timer = 0f;
    void Update()
    {
        timer += Time.deltaTime;
        RaycastHit hit;
        Physics.Raycast(transform.position, transform.forward, out hit, rayDistance);
        Debug.DrawRay(transform.position, transform.forward, Color.red); // The raycast is fine the bullets are fucked up

        if (Mouse.current.leftButton.isPressed && timer > cooldown)
        {
            if (bullet != null)
            {
                var newBullet = Instantiate(bullet, transform.position, quaternion.Euler(0,0,0));
                Destroy(newBullet, 3f);
                timer = 0;
            }
        }

        if (realAim != null && hit.point != null)
        {
            Vector3 newPosition = new Vector3(hit.point.x, hit.point.y, hit.point.z);
            Vector3 newNotFuckedPosition = Camera.main.WorldToScreenPoint(newPosition);
            realAim.transform.position = newNotFuckedPosition;
            // Debug.Log(realAim.transform.position);
            // Debug.Log(hit.point);
        }




    }
}
