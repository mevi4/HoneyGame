using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class InterfaceScript : MonoBehaviour
{
    Label timer;
    Label foodCountText;
    Image foodIcon;
    Button next_level;
    Button again_button;
    Label win_text;

    private int currentFood = 0;
    private float startTime;

    public int CurrentFood
    {
        get { return currentFood; }
    }

    private void Awake()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        timer = root.Q("Timer") as Label;
        foodCountText = root.Q("FoodCountText") as Label;
        foodIcon = root.Q("FoodIcon") as Image;
        win_text = root.Q("WinText") as Label;

        startTime = Time.time;

        next_level = root.Q("continueButton") as Button;
        if (next_level != null)
        {
            next_level.RegisterCallback<ClickEvent>(nextLevel);
        }

        again_button = root.Q("againButton") as Button;
        if (again_button != null)
        {
            again_button.RegisterCallback<ClickEvent>(restartLevel);
        }

        if (win_text != null)
        {
            win_text.visible = false;
        }
    }

    void Update()
    {
        if (timer != null)
        {
            float elapsedTime = Time.time - startTime;
            timer.text = Mathf.FloorToInt(elapsedTime).ToString();
        }
    }

    public void CollectFood()
    {
        currentFood++;
        UpdateFoodDisplay();
    }

    private void UpdateFoodDisplay()
    {
        if (foodCountText != null)
        {
            foodCountText.text = currentFood.ToString();
        }
    }

    void nextLevel(ClickEvent evt)
    {
        TryCompleteLevel();
    }

    void restartLevel(ClickEvent evt)
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public bool TryCompleteLevel()
    {
        if (currentFood >= 5)
        {
            if (IsLastLevel())
            {
                ShowVictory();
                return true;
            }
            else
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
                Time.timeScale = 1;
                return true;
            }
        }
        else
        {
            Debug.Log("Нужно больше корма! Сейчас: " + currentFood + ", нужно: 5");
            ShowNotEnoughFoodMessage();
            return false;
        }
    }

    private bool IsLastLevel()
    {
        return SceneManager.GetActiveScene().buildIndex == 5;
    }

    private void ShowVictory()
    {
        Time.timeScale = 0;

        if (win_text != null)
        {
            win_text.text = "VICTORY!";
            win_text.visible = true;
            win_text.style.display = DisplayStyle.Flex;
        }

        if (next_level != null)
        {
            next_level.visible = false;
            next_level.style.display = DisplayStyle.None;
        }

        if (again_button != null)
        {
            again_button.text = "AGAIN?";
            again_button.visible = true;
            again_button.style.display = DisplayStyle.Flex;
            again_button.SetEnabled(true);

            again_button.clickable = new Clickable(() => {
                RestartGame();
            });
        }
    }

    private void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }

    private void ShowNotEnoughFoodMessage()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        var messageLabel = root.Q("TempMessage") as Label;

        if (messageLabel != null)
        {
            messageLabel.text = "Нужно собрать 5 корма!";
            messageLabel.visible = true;
            messageLabel.style.display = DisplayStyle.Flex;

            HideMessageAfterDelay(messageLabel, 2f);
        }
        else
        {
            Debug.LogError("TempMessage не найден в UI!");
        }
    }

    private async void HideMessageAfterDelay(Label label, float delay)
    {
        await System.Threading.Tasks.Task.Delay((int)(delay * 1000));
        if (label != null)
        {
            label.visible = false;
            label.style.display = DisplayStyle.None;
        }
    }

    public void ResetTimer()
    {
        startTime = Time.time;
    }
}