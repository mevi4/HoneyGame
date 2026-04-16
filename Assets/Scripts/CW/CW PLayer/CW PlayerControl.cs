using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class CWPlayerControl : MonoBehaviour
{
    InputAction move, jump;
    Rigidbody2D rb;
    Vector2 move_direction;

    public float speed = 125f;
    public float max_speed = 5f;
    public float jump_force = 70f;
    public float acceleration = 50f;
    public float ground_drag = 5f;
    public float air_control = 0.5f;

    public bool is_grounded = false;

    public int maxHealth = 3;
    private int currentHealth;

    public float invincibilityTime = 1.5f;
    private float invincibilityTimer = 0;

    private SpriteRenderer spriteRenderer;
    private UIDocument interface_document;
    private Label healthText;
    private Button continueButton;
    private Button againButton;
    private Label winText;
    private InterfaceScript interfaceScript;

    void Start()
    {
        move = InputSystem.actions.FindAction("Move");
        jump = InputSystem.actions.FindAction("Jump");
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        currentHealth = maxHealth;

        interface_document = GameObject.FindGameObjectWithTag("UI").GetComponent<UIDocument>();
        interfaceScript = GameObject.FindGameObjectWithTag("UI").GetComponent<InterfaceScript>();
        healthText = interface_document.rootVisualElement.Q("HealthText") as Label;
        continueButton = interface_document.rootVisualElement.Q("continueButton") as Button;
        againButton = interface_document.rootVisualElement.Q("againButton") as Button;
        winText = interface_document.rootVisualElement.Q("WinText") as Label;

        UpdateHealthDisplay();
    }

    void FixedUpdate()
    {
        move_direction = move.ReadValue<Vector2>();

        float currentAcceleration = is_grounded ? acceleration : acceleration * air_control;
        float targetSpeed = move_direction.x * max_speed;
        float speedDifference = targetSpeed - rb.linearVelocity.x;
        float movement = speedDifference * currentAcceleration;

        rb.AddForceX(movement);

        if (is_grounded && Mathf.Abs(move_direction.x) < 0.1f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x * 0.9f, rb.linearVelocity.y);
        }

        if (jump.IsPressed() && is_grounded)
        {
            rb.AddForceY(jump_force);
        }
    }

    void Update()
    {
        if (invincibilityTimer > 0)
        {
            invincibilityTimer -= Time.deltaTime;
            float alpha = Mathf.Sin(Time.time * 20) * 0.5f + 0.5f;
            spriteRenderer.color = new Color(1, 1, 1, alpha);
        }
        else
        {
            spriteRenderer.color = Color.white;
        }
    }

    public void TakeDamage(int damage)
    {
        if (invincibilityTimer > 0) return;

        currentHealth -= damage;
        UpdateHealthDisplay();

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            invincibilityTimer = invincibilityTime;
        }
    }

    private void UpdateHealthDisplay()
    {
        if (healthText != null)
        {
            healthText.text = currentHealth.ToString();
        }
    }

    private void Die()
    {
        Time.timeScale = 0;

        if (interface_document != null)
        {
            if (winText != null)
            {
                winText.text = "GAME OVER";
                winText.visible = true;
                winText.style.display = DisplayStyle.Flex;
                winText.style.color = new StyleColor(new Color(132 / 255f, 41 / 255f, 41 / 255f));
                winText.style.opacity = 1;
            }

            if (continueButton != null)
            {
                continueButton.visible = false;
                continueButton.style.display = DisplayStyle.None;
            }

            if (againButton != null)
            {
                againButton.visible = true;
                againButton.style.display = DisplayStyle.Flex;
                againButton.SetEnabled(true);
                againButton.style.opacity = 1;
                againButton.style.unityBackgroundImageTintColor = new StyleColor(new Color(241 / 255f, 216 / 255f, 194 / 255f));

                againButton.clickable = new Clickable(() => {
                    RestartLevel();
                });

                againButton.RegisterCallback<ClickEvent>(evt => RestartLevel());
            }
        }
    }

    private void RestartLevel()
    {
        Time.timeScale = 1;
        if (interfaceScript != null)
        {
            interfaceScript.ResetTimer();
        }
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnDestroy()
    {
        if (againButton != null)
        {
            againButton.clickable = null;
        }
    }
}