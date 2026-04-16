using UnityEngine;

public class CatFood : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Кот съел корм!");

            InterfaceScript uiScript = FindObjectOfType<InterfaceScript>();

            if (uiScript != null)
            {
                Debug.Log("Интерфейс найден! Вызываем CollectFood()");
                uiScript.CollectFood();
            }
            else
            {
                Debug.LogError("InterfaceScript НЕ НАЙДЕН на сцене!");
            }

            Destroy(gameObject);
        }
    }
}