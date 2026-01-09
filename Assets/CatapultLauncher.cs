using UnityEngine;
using System.Collections;

public class CatapultLauncher : MonoBehaviour
{

    public GameObject projectilePrefab;
    public Transform spawnPoint;


    public float initialVelocity = 0f;   // u
    public float timeApplied = 0.2f;      // t


    public float minAngle = -45f;         // Pull-back angle
    public float maxAngle = 0f;           // Rest / release angle
    public float rotationSpeed = 120f;    // Degrees per second

    private bool isLaunching = false;

    private GameObject currentProjectile;

    public float chargeValue = 0f;
    public float incrementStep = 0.1f;


    void Update()
    {
        if (!isLaunching &&
           (Input.GetMouseButtonDown(0)))
        {
            StartCoroutine(StartLaunch());

        }

        if (isLaunching)
        {
            chargeValue = Mathf.Clamp(chargeValue + incrementStep * (Time.deltaTime * 10) ,0f,1f);
        }

        if (isLaunching &&
   (Input.GetMouseButtonUp(0)))
        {
            StartCoroutine(EndLaunch());
        }
    }

    IEnumerator StartLaunch()
    {
        isLaunching = true;

        // 1️⃣ Rotate backward (pull)
        yield return RotateToAngle(minAngle);
        SpawnProjectile();

        // Small delay for visual clarity
       yield return new WaitForSeconds(0.2f);



    }

    IEnumerator EndLaunch()
    {
        yield return new WaitForSeconds(0.2f);

        // 2️⃣ Rotate forward (release)
        yield return RotateToAngle(maxAngle);

        // 3️⃣ Launch projectile
        LaunchProjectile();

        isLaunching = false;
    }

        IEnumerator RotateToAngle(float targetAngle)
    {
        while (Mathf.Abs(NormalizeAngle(transform.localEulerAngles.y) - targetAngle) > 0.5f)
        {
            float currentY = NormalizeAngle(transform.localEulerAngles.y);
            float newY = Mathf.MoveTowards(
                currentY,
                targetAngle,
                rotationSpeed * Time.deltaTime
            );

            transform.localEulerAngles = new Vector3(0f, newY, 0f);
            if (currentProjectile != null)
            {
                currentProjectile.transform.position = spawnPoint.transform.position;
            }
            yield return null;
        }
    }

    void SpawnProjectile()
        {
            GameObject projectile = Instantiate(
            projectilePrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        

        currentProjectile = projectile;
        Rigidbody rb = currentProjectile.GetComponent<Rigidbody>();
        rb.isKinematic = true; 

    }

    void LaunchProjectile()
    {
        Rigidbody rb = currentProjectile.GetComponent<Rigidbody>();
        rb.isKinematic = false;
        // v = u + at
        float finalVelocity = initialVelocity + ((rotationSpeed/3) * timeApplied * chargeValue);

        Vector3 launchDirection = (-spawnPoint.forward * 0.5f) + spawnPoint.right;

        rb.AddForce(launchDirection * finalVelocity, ForceMode.Impulse);

        Destroy(currentProjectile, 7);

        currentProjectile = null;
        chargeValue = 0f;
    }

    // Fix Unity's 0–360 angle issue
    float NormalizeAngle(float angle)
    {
        if (angle > 180f)
            angle -= 360f;
        return angle;
    }
}
