using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class GenericGun : MonoBehaviour
{
    [Header("Weapon")]
    public int clipMax = 30;
    public int clipCurrent = 30;
    public bool automatic = true;
    [Min(1f/60f)]
    public float fireRate = 0.1f;
    public float reloadTime = 0.5f;
    [Header("Firing")]
    public UnityEvent onFire;
    public Transform firePoint;
    public GameObject bullet;
    [Header("Animation")]
    public float positionRecover;
    public float rotationRecover;
    public Vector3 knockbackPosition;
    public Vector3 knockbackRotation;
    Vector3 originalPosition;
    Quaternion originalRotation;
    
    [SerializeField] private CharacterMover cMover;
    private float reloadTimer = 0;
    private float firingTimer;
    // private GameObject[] bulletPull;
    private int currentBullet = 0;
    private void Start()
    {
        // bulletPull = new GameObject[90];

        // for (int i = 0; i < 90; i++)
        // {
        //     bulletPull[i] = Instantiate(bullet);
        //     bulletPull[i].SetActive(false);
        // }
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
    }

    void Update()
    {
        transform.localPosition = Vector3.Lerp(transform.localPosition, originalPosition, positionRecover * Time.deltaTime);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, originalRotation, rotationRecover * Time.deltaTime);
        firingTimer += Time.deltaTime;

        if (cMover.input.Player.ChangeRiffleMode.WasPressedThisFrame())
        {
            automatic = !automatic;
            Debug.Log("Changed firing mode");
        }

        if (clipCurrent <= 0)
        {
            reloadTimer += Time.deltaTime;

            if (reloadTimer > reloadTime)
            {
                clipCurrent = clipMax;
                reloadTimer = 0;
            }

            return;
        }

        if (automatic)
        {
            if (Mouse.current.leftButton.isPressed)
            {
                if (firingTimer > fireRate)
                {
                    Fire();
                    firingTimer = 0;
                }
            }
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (firingTimer > fireRate)
            {
                Fire();
                firingTimer = 0;
            }
        }

    }
    public void Fire()
    {
        Destroy(Instantiate(bullet, firePoint.position, firePoint.rotation), 10);

        // if (currentBullet > 0 && currentBullet <= 89) currentBullet++;
        // else currentBullet = 0;

        // bulletPull[currentBullet].GetComponentInChildren<GameObject>().transform.position = firePoint.position;
        // bulletPull[currentBullet].transform.rotation = firePoint.rotation;
        // bulletPull[currentBullet].SetActive(true);

        onFire.Invoke();
        StartCoroutine(Knockback_Corutine());
        clipCurrent--;
    }
    IEnumerator Knockback_Corutine()
    {
        yield return null;
        transform.localPosition -= new Vector3(Random.Range(-knockbackPosition.x, knockbackPosition.x), Random.Range(0, knockbackPosition.y), Random.Range(-knockbackPosition.z, -knockbackPosition.z * .5f));
        transform.localEulerAngles -= new Vector3(Random.Range(knockbackRotation.x * 0.5f, knockbackRotation.x), Random.Range(-knockbackRotation.y, knockbackRotation.y), Random.Range(-knockbackRotation.z, knockbackRotation.z));
    }
}
