using UnityEngine;

public class CameraControl : MonoBehaviour
{
    public GameObject target;
    public float dead_zone = 10f; // Добавила значение по умолчанию
    public float speed = 10f; // Добавила значение по умолчанию

    private void Awake()
    {
        // Ищем игрока при запуске
        FindPlayer();
    }

    private void FindPlayer()
    {
        target = GameObject.FindGameObjectWithTag("Player");

        // Если не нашли по тегу, ищем по имени
        if (target == null)
        {
            target = GameObject.Find("Player");
        }

        // Если все еще не нашли, пишем ошибку
        if (target == null)
        {
            Debug.LogError("CameraControl: Player not found! Make sure Player has tag 'Player'");
        }
    }

    void Update()
    {
        // Проверяем, есть ли игрок
        if (target == null)
        {
            // Пробуем найти снова (на случай если игрок появился позже)
            FindPlayer();
            return; // Выходим из Update, если игрока нет
        }

        // Проверяем расстояние до игрока
        if (Vector2.Distance(transform.position, target.transform.position) > dead_zone)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target.transform.position + new Vector3(0, 0, -10),
                speed * Time.deltaTime
            );
        }
    }

    // Для отладки - показываем зону в редакторе
    private void OnDrawGizmosSelected()
    {
        if (target != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, dead_zone);
        }
    }
}