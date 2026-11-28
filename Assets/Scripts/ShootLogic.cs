using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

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

        if (Mouse.current.leftButton.isPressed && timer > cooldown)
        {
            if (bullet != null)
            {
                var newBullet = Instantiate(bullet, transform.position, quaternion.Euler(0,0,0));
                Destroy(newBullet, 3f);
                timer = 0;
            }
        }

        if (realAim != null)
        {
            realAim.transform.position += hit.point;
        }


    }
}
