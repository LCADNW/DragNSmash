using System.Collections;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class DragonMovement : Entity
{
    [Header("Movement")]
    [SerializeField] float moveSpeed = 10f;
    public bool isFlying = false;
    public bool isGrounded
    {
        get { return !isFlying; }
    }
    private Rigidbody2D rb;
    private Vector2 moveInput;

    [Header("Camera")]
    [SerializeField] CinemachineCamera dragonCamera;
    [SerializeField] float groundedFOV;
    [SerializeField] float flyingFOV;
    [SerializeField] float cameraTransitionSpeed;

    [Header("UI")]
    [SerializeField] TMP_Text playerHealth;
    [SerializeField] TMP_Text flyingText;

    [Header("Sprites")]
[SerializeField] private SpriteRenderer dragonSprite;
[SerializeField] private Sprite groundedSprite;
[SerializeField] private Sprite flyingSprite;
    [SerializeField] private Color damageColor = Color.red;
    [SerializeField] private float flashDuration = 0.1f;

    private Color originalColor;
    private Coroutine flashCoroutine;

    [Header("Audio")]
 [SerializeField] private AudioSource audioSource;
 [SerializeField] private AudioClip damageSound;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        UpdateGapCollision();
        UpdatePlayerHealthUI();
        UpdateSprite();
        originalColor = dragonSprite.color;
    }

    public override void TakeDamage(float damage)
    {
        if (isFlying)
        {
            damage *= 2f;
        }

        if (damage > 0.4f)
        {
            audioSource.PlayOneShot(damageSound);

        }
        base.TakeDamage(damage);

        //dmg flash coroutine begin - after takedamage.
        if (damage > 0.4f)
        {
            if (flashCoroutine != null)
                StopCoroutine(flashCoroutine);

            flashCoroutine = StartCoroutine(FlashDamage());
        }
            
        //update ui
        UpdatePlayerHealthUI();

       
    }

    private IEnumerator FlashDamage()
    {
        dragonSprite.color = damageColor;

        yield return new WaitForSeconds(flashDuration);

        dragonSprite.color = originalColor;
    }

    public override void HealDamage(float healing)
    {
        base.HealDamage(healing);
        UpdatePlayerHealthUI();
    }

    private void UpdatePlayerHealthUI()
    {
        // instead of putting this in Update(), I wanted to have it play on the TakeDamage method I made!
        playerHealth.text = "Stamina: " + currentHealth.ToString();
    }

    private void UpdateCameraZoom()
    {
        // first time using if statement skip: if flying --> use flyingFOV, if not use groundedFOV 
        float targetFOV = isFlying ? flyingFOV : groundedFOV;

        var lens = dragonCamera.Lens;

        // get lens variable and Mathf.Lerp (transition between value a and b, modified by c) and cycle between the lens, the targetFOV, by the cameraTS
        lens.OrthographicSize = Mathf.Lerp(lens.OrthographicSize, targetFOV, cameraTransitionSpeed * Time.deltaTime);

        // puts the changes on and gives the new info back to the lens variable
        dragonCamera.Lens = lens;
    }


    void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
    }

    void Update()
    {
        if (isFlying)
        {
            moveSpeed = 20f;

        }

        if (isGrounded)
        {
            moveSpeed = 10f;
        }
    }

    private void UpdateSprite()
    {
        if (isFlying)
        {
            dragonSprite.sprite = flyingSprite;
        }
        else
        {
            dragonSprite.sprite = groundedSprite;
        }
    }

    private void UpdateGapCollision()
    {
        int playerLayer = LayerMask.NameToLayer("Player");
        int gapLayer = LayerMask.NameToLayer("Gap");

        Physics2D.IgnoreLayerCollision(
            playerLayer,
            gapLayer,
            isFlying
        );
    }

    private Coroutine zoomCoroutine;
    public void OnFly()
    {
        isFlying = !isFlying;
        UpdateGapCollision();
        UpdateSprite();

        if (zoomCoroutine != null)
            StopCoroutine(zoomCoroutine);

        zoomCoroutine = StartCoroutine(CameraZoom());
    }
    private IEnumerator CameraZoom()
    {
        float targetZoom = isFlying ? flyingFOV : groundedFOV;

        while (Mathf.Abs(dragonCamera.Lens.OrthographicSize - targetZoom) > 0.01f)
        {
            UpdateCameraZoom();
            yield return null;
        }
    }
    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public override void Die()
    {
        Debug.Log("player died");
        base.Die();

        GameManager.Instance.AttemptAgain();
    }

    public void Win()
    {
        GameManager.Instance.CompleteLevel();
    }

}



