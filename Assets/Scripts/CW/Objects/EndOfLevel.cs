using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class EndOfLevel : MonoBehaviour
{
    UIDocument interface_document;
    Button continue_button;
    Button again_button;
    Label win_text;
    Label temp_message;

    private void Awake()
    {
        interface_document = GameObject.FindGameObjectWithTag("UI").GetComponent<UIDocument>();
        continue_button = interface_document.rootVisualElement.Q("continueButton") as Button;
        again_button = interface_document.rootVisualElement.Q("againButton") as Button;
        win_text = interface_document.rootVisualElement.Q("WinText") as Label;
        temp_message = interface_document.rootVisualElement.Q("TempMessage") as Label;

        if (continue_button != null)
        {
            continue_button.SetEnabled(false);
            continue_button.visible = false;
        }

        if (again_button != null)
        {
            again_button.SetEnabled(false);
            again_button.visible = false;
        }

        if (win_text != null)
            win_text.visible = false;

        if (temp_message != null)
            temp_message.visible = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            InterfaceScript uiScript = FindObjectOfType<InterfaceScript>();

            if (uiScript != null)
            {
                if (uiScript.CurrentFood >= 5)
                {
                    uiScript.TryCompleteLevel();
                }
                else
                {
                    if (temp_message != null)
                    {
                        StartCoroutine(ShowTempMessage("I WANT MORE FOOD!"));
                    }
                }
            }
        }
    }

    private IEnumerator ShowTempMessage(string message)
    {
        if (temp_message != null)
        {
            temp_message.text = message;
            temp_message.visible = true;
            temp_message.style.display = DisplayStyle.Flex;

            float waitTime = 2f;
            float elapsed = 0f;
            while (elapsed < waitTime)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            temp_message.visible = false;
            temp_message.style.display = DisplayStyle.None;
        }
    }
}