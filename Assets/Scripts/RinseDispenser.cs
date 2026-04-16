using UnityEngine;
using System.Collections;

public class RinseDispenser : MonoBehaviour
{
    public GameObject waterDropPrefab;
    public Transform[] shootPoints;
    public float shootInterval = 2f;
    public float bulletSpeed = 5f;
    public int shotsPerBurst = 3;
    public float burstInterval = 0.2f;
    public float startDelay = 0f;

    void Start()
    {
        StartCoroutine(ShootRoutine());
    }

    IEnumerator ShootRoutine()
    {
        yield return new WaitForSeconds(startDelay);

        while (true)
        {
            yield return new WaitForSeconds(shootInterval);

            for (int i = 0; i < shotsPerBurst; i++)
            {
                Shoot();
                yield return new WaitForSeconds(burstInterval);
            }
        }
    }

    void Shoot()
    {
        if (shootPoints.Length == 0) return;

        foreach (Transform shootPoint in shootPoints)
        {
            GameObject drop = Instantiate(waterDropPrefab, shootPoint.position, Quaternion.identity);
            WaterDrop waterDrop = drop.GetComponent<WaterDrop>();

            if (waterDrop != null)
            {
                waterDrop.speed = bulletSpeed;

                Vector2 direction = shootPoint.up * -1;

                waterDrop.SetDirection(direction);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        if (shootPoints != null)
        {
            foreach (Transform point in shootPoints)
            {
                if (point != null)
                {
                    Gizmos.DrawWireSphere(point.position, 0.2f);
                    Vector2 direction = point.up * -1;
                    Gizmos.DrawLine(point.position, point.position + (Vector3)direction * 2);
                }
            }
        }
    }
}