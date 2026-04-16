using UnityEngine;

public class Flag : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            InterfaceScript uiScript = FindObjectOfType<InterfaceScript>();

            if (uiScript != null)
            {
                Debug.Log("У игрока " + uiScript.CurrentFood + " корма");

                if (uiScript.CurrentFood >= 5)
                {
                    uiScript.TryCompleteLevel();
                }
                else
                {
                    Debug.Log("Иди собирай дальше!");
                }
            }
        }
    }
}