using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public int coins;
    public static int health = 100;
    public int playerIndex = 1;
    public float moveSpeed = 10f;
    public float jumpForce = 7.5f;
    public float jumpContinuesForce = 0.5f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public float fireRate;
    private float fireTimer;

    [Header("Invincibility")]
    public float IFrameDuration = 1f;
    private bool isInvincible;

    [Header("Wall sliding")]
    public float wallCheckDistance = 0.45f;
    public float wallSlideSpeed = 2f;
    private bool isTouchingWall;
    private bool isWallSliding;

    public ParticleSystem wallSlideParticles;

    public Vector3 particleOffsetRight = new Vector3(0.405f, 0.164f, 0f);
    public Vector3 particleOffsetLeft = new Vector3(-0.405f, 0.164f, 0f);

    private ParticleSystem.EmissionModule wallSlideEmission;

    [Header("Crouch")]
    public float crouchSpeed = 2f;
    public KeyCode crouchKeyP1 = KeyCode.S;
    public KeyCode crouchKeyP2 = KeyCode.DownArrow;

    private bool isCrouching;
    private CapsuleCollider2D capsuleCollider;
    private Vector2 originalColliderSize;

    private Rigidbody2D rb;
    private bool isGrounded;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private AudioSource audioSource;

    public int extraJumpsValue = 1;
    private int extraJumps;
    private Image healthImage;
    public AudioClip jumpClip;
    public AudioClip hurtClip;

    public float jumpBufferTime = 0.15f;
    private float jumpBufferCounter;

    public float coyoteTime = 0.2f;
    private float coyoteTimeCounter;

    public bool speedBoost;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        extraJumps = extraJumpsValue;
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        healthImage = GameObject.FindWithTag("Health").GetComponent<Image>(); 

        capsuleCollider = GetComponent<CapsuleCollider2D>();
        originalColliderSize = capsuleCollider.size;


        if (CheckPoint.savedPosition != Vector2.zero)
        {
            transform.position = CheckPoint.savedPosition;
        }

        wallSlideEmission = wallSlideParticles.emission;
    }

    // Update is called once per frame
    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");
        //rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocityY);
        if (rb.linearVelocityX != 0 && !isTouchingWall) //waarom niet right left input checking?
        {
            if (rb.linearVelocityX > 0)
            {
                spriteRenderer.flipX = false;
            }
            else
            {
                spriteRenderer.flipX = true;
            }
        }

        if (isGrounded) //if back on ground, reset value. Value remains same.
        {
            extraJumps = extraJumpsValue; //extra jumps is the only one that changes
            coyoteTimeCounter = coyoteTime;
        }
        else 
        {
            coyoteTimeCounter -= Time.deltaTime;
        }
        if (JumpPressed()) //if you press spacebar, counter is 0.15
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else //else if not pressing spacebar, -time
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        if (jumpBufferCounter > 0f) 
        {
            if (isWallSliding)
            {
                float direction = spriteRenderer.flipX ? 1 : -1;
                rb.linearVelocity = new Vector2(direction * 8f,jumpForce);

                spriteRenderer.flipX = !spriteRenderer.flipX;
                jumpBufferCounter = 0f;
                PlaySFX(jumpClip);
            }


            if (coyoteTimeCounter > 0f)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                PlaySFX(jumpClip);
                coyoteTimeCounter = 0f;
                jumpBufferCounter = 0f;
            }
            else if (extraJumps > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                extraJumps--;
                PlaySFX(jumpClip);
                jumpBufferCounter = 0f;
            }
        }

        if (JumpHeld() && rb.linearVelocityY > 0) //adds higher jump
        {
            rb.AddForceY(jumpContinuesForce);
        }
        SetAnimation(moveInput);

        if (playerIndex == 1)
        {
            healthImage.fillAmount = health / 100f;
        }

        if (rb.linearVelocityY < 0) //adds gravity based on apex of jump
        {
            rb.gravityScale = 2;
        }
        else
        {
            rb.gravityScale = 1;
        }

        if (transform.position.y < -10)
        {
            Die();
        }

        bool crouchInput = playerIndex == 1 ? Input.GetKey(crouchKeyP1) : Input.GetKey(crouchKeyP2);

        if (crouchInput)
        {
            StartCrouch();
        }
        else
        {
            StopCrouch();
        }
        HandleShooting();
        HandleWallSlide();
    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        isTouchingWall = Physics2D.Raycast(transform.position, spriteRenderer.flipX ? Vector2.left : Vector2.right, wallCheckDistance, groundLayer);


        float moveInput = GetHorizontal();
        float currentSpeed = isCrouching ? crouchSpeed : moveSpeed;
        rb.AddForce(new Vector2(moveInput * moveSpeed * 50, 0f), ForceMode2D.Force);

        if (!speedBoost)
        {
            rb.linearVelocity = new Vector2(Mathf.Clamp(rb.linearVelocity.x, -moveSpeed, moveSpeed), rb.linearVelocity.y);
        }
    } //positie, radius waaromheen die moet checken, checken welke layer

    private void SetAnimation(float moveInput)
    {
        if (isCrouching)
        {
            animator.Play("PlayerCrouch");
            return;
        }
        if (isGrounded)
        {
            if (moveInput == 0)
            {
                animator.Play("PlayerIdle");
            }
            else
            {
                animator.Play("PlayerRun");
            }
        }
        else
        {
            if (isWallSliding)
            {
                animator.Play("PlayerWallSlide");
            }

            else if (rb.linearVelocityY > 0)
            {
                animator.Play("PlayerJump");           
            }
            else
            {
                animator.Play("PlayerFall");
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Damage")
        {
            Enemy enemy = collision.gameObject.GetComponent<Enemy>();
            if(enemy != null)
            {
                if(enemy.transform.position.y + 0.3f < transform.position.y)
                {
                    Destroy(enemy.gameObject);
                    return;
                }
            }
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            if (isInvincible) return;
            health -= 25;
            PlaySFX(hurtClip);
            StartCoroutine(BlinkRed()); //Can momentarily stop a system

            StartCoroutine(InvincibilityFrames());

            if (health <= 0)
            {
                Die();
            }
        }
        if (collision.gameObject.tag == "BouncePad")
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * 1.5f);
        }


    }
    private IEnumerator BlinkRed() //INTERFACE SOORT VAN CONTRACT WAAR IETS AAN MOET VOLDOEN
    {
       
        spriteRenderer.color = new Color(Color.red.r, Color.red.g, Color.red.g, spriteRenderer.color.a);
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = new Color(Color.white.r, Color.white.g, Color.white.g, spriteRenderer.color.a);
    }

    private void Die()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    public void PlaySFX(AudioClip audioClip, float volume = 1f) //public om het 1 keer te gebruiken
    {
        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.Play();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "PirateToken")
        {
            extraJumps = 2;
            collision.gameObject.GetComponent<Respawnable>().Hide();
        }

        else if (collision.gameObject.tag == "HealthToken")
        {
            health += 50;
            if (health > 100)
            {
                health = 100;
            }
            collision.gameObject.GetComponent<Respawnable>().Hide();
        }
    }

    private void HandleShooting()
    {
        fireTimer -= Time.deltaTime;
        if(ShootPressed() && fireTimer <= 0f)
        {
            Shoot();
            fireTimer = fireRate;
        }
    }
    private void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);

        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (spriteRenderer.flipX)
        {
            bulletScript.SetDirection(Vector2.left);
        }
        else
        {
            bulletScript.SetDirection(Vector2.right);
        }
    }

    private IEnumerator InvincibilityFrames()
    {
        isInvincible = true;
        float elapsed = 0f;

        while(elapsed < IFrameDuration)
        {
            spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 0.3f);
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 1f);

            elapsed += 0.2f;
        }
        spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, 1f);
        isInvincible = false;
    }

    private void HandleWallSlide()
    {
        if (isTouchingWall && !isGrounded && rb.linearVelocityY < 0.15f)
        {
            isWallSliding = true;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(rb.linearVelocity.y, -wallSlideSpeed));
            wallSlideEmission.rateOverTime = 10f;
            wallSlideParticles.transform.localPosition = spriteRenderer.flipX ? particleOffsetLeft : particleOffsetRight;
        }
        else
        {
            isWallSliding = false;
            wallSlideEmission.rateOverTime = 0f;
        }
    }

    float GetHorizontal()
    {
        return playerIndex == 1 ? Input.GetAxis("Horizontal") : Input.GetAxis("Horizontal2");
    }
    bool JumpPressed()
    {
        return playerIndex == 1 ? Input.GetKeyDown(KeyCode.W) : Input.GetKeyDown(KeyCode.UpArrow);
    }

    bool JumpHeld()
    {
        return playerIndex == 1 ? Input.GetKey(KeyCode.W) : Input.GetKey(KeyCode.UpArrow);
    }

    bool ShootPressed()
    {
        return playerIndex == 1 ? Input.GetKeyDown(KeyCode.Q) : Input.GetKeyDown(KeyCode.M);
    }

    void StartCrouch()
    {
        if (isCrouching) return;
        isCrouching = true;
        capsuleCollider.size = new Vector2(originalColliderSize.x, originalColliderSize.y * 0.5f);
    }

    void StopCrouch()
    {
        if (!isCrouching) return;
        isCrouching = false;
        capsuleCollider.size = originalColliderSize;
    }
}
