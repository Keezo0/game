using UnityEngine;

public enum PlayerMode { Ball, Ship }

[RequireComponent(typeof(Rigidbody2D), typeof(AudioSource))]
public class Player : MonoBehaviour
{
    public static Player I { get; private set; }

    public LayerMask ground;
    public GameObject shieldVisual;
    public GameObject shipVisual;
    public ParticleSystem flipParticles;
    public AudioClip flipSound, pickupSound, hitSound;
    public AudioClip portalSound;
    public float shieldTime = 5f;
    public float shipUpSpeed = 4.5f;
    public float shipDownSpeed = 3.5f;

    public PlayerMode Mode { get; private set; }

    Rigidbody2D rb;
    AudioSource sound;
    SpriteRenderer ballRenderer;
    BoxCollider2D col;
    Vector2 ballCollider;
    float ballGravity;
    bool hasShield;
    float shieldLeft;
    bool hold;

    void Awake()
    {
        I = this;
        rb = GetComponent<Rigidbody2D>();
        sound = GetComponent<AudioSource>();
        ballRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();
        ballCollider = col.size;
        ballGravity = Mathf.Abs(rb.gravityScale);
        Mode = PlayerMode.Ball;
        if (shipVisual) shipVisual.SetActive(false);
        SetShield(false);
    }

    void Update()
    {
        if (!GameManager.I.IsPlaying) return;

        if (hasShield)
        {
            shieldLeft -= Time.deltaTime;
            if (shieldLeft <= 0) SetShield(false);
            else if (shieldVisual)
                shieldVisual.SetActive(
                    shieldLeft > 1.5f || Mathf.Repeat(shieldLeft, 0.3f) > 0.15f);
        }

        if (Mode == PlayerMode.Ship)
        {
            hold = Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space);
            if (shipVisual)
                shipVisual.transform.localRotation = Quaternion.RotateTowards(
                    shipVisual.transform.localRotation,
                    Quaternion.Euler(0, 0, hold ? 20f : -20f),
                    240f * Time.deltaTime);
            return;
        }

        if (Input.GetKeyDown(KeyCode.Space) && rb.IsTouchingLayers(ground)) Flip();
    }

    void FixedUpdate()
    {
        if (!GameManager.I.IsPlaying || Mode != PlayerMode.Ship) return;
        rb.linearVelocity = new Vector2(0, hold ? shipUpSpeed : -shipDownSpeed);
    }   

    void Flip()
    {
        rb.gravityScale *= -1;
        Vector3 scale = transform.localScale;
        scale.y *= -1;
        transform.localScale = scale;
        if (flipParticles) flipParticles.Play();
        Play(flipSound);
    }

    public void SetMode(PlayerMode newMode)
    {
        if (Mode == newMode) return;
        Mode = newMode;
        hold = false;

        Vector3 scale = transform.localScale;
        scale.y = Mathf.Abs(scale.y);
        transform.localScale = scale;

        if (Mode == PlayerMode.Ship)
        {
            rb.gravityScale = 0f;
            col.size = new Vector2(0.9f, 0.6f);
            if (ballRenderer) ballRenderer.enabled = false;
            if (shipVisual) shipVisual.SetActive(true);
        }
        else
        {
            rb.gravityScale = ballGravity;
            col.size = ballCollider;
            if (ballRenderer) ballRenderer.enabled = true;
            if (shipVisual) shipVisual.SetActive(false);
        }

        rb.linearVelocity = Vector2.zero;
        if (flipParticles) flipParticles.Play();
        Play(portalSound);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!GameManager.I.IsPlaying) return;

        if (other.TryGetComponent(out Pickup pickup))
        {
            if (pickup.isShield) SetShield(true);
            else GameManager.I.AddCoin(pickup.score);
            Play(pickupSound);
            Destroy(other.gameObject);
        }
        else if (other.TryGetComponent(out Portal portal))
        {
            SetMode(portal.targetMode);
            Destroy(other.gameObject);
        }
        else if (other.TryGetComponent(out Obstacle _))
        {
            Play(hitSound);
            if (hasShield)
            {
                SetShield(false);
                Shatter.Burst(other.GetComponent<SpriteRenderer>(), 0.2f,
                    new Vector2(-GameManager.I.Speed * 0.3f, 3f));
                Destroy(other.gameObject);
            }
            else
            {
                Explode();
                GameManager.I.Die();
            }
        }
    }

    void Explode()
    {
        SetShield(false);
        SpriteRenderer view = Mode == PlayerMode.Ship && shipVisual
            ? shipVisual.GetComponent<SpriteRenderer>()
            : ballRenderer;
        Shatter.Burst(view, 0.08f, new Vector2(1f, 5f));
        view.enabled = false;
        if (TryGetComponent(out TrailRenderer trail)) trail.enabled = false;
        rb.simulated = false;
    }

    void SetShield(bool on)
    {
        hasShield = on;
        if (on) shieldLeft = shieldTime;
        if (shieldVisual) shieldVisual.SetActive(on);
    }

    void Play(AudioClip clip)
    {
        if (clip) sound.PlayOneShot(clip);
    }
}
