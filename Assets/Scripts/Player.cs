using UnityEngine;

// Режим игрока: шарик переворачивает гравитацию, самолёт летит, пока зажата кнопка.
public enum PlayerMode { Ball, Ship }

// Переворот гравитации, полёт самолёта, подбор бонусов, щит и смерть.
[RequireComponent(typeof(Rigidbody2D), typeof(AudioSource))]
public class Player : MonoBehaviour
{
    public static Player I { get; private set; }

    public LayerMask ground;
    public GameObject shieldVisual;      // дочерний полупрозрачный круг
    public GameObject shipVisual;        // дочерний треугольник-самолёт
    public ParticleSystem flipParticles; // можно оставить пустым
    public AudioClip flipSound, pickupSound, hitSound; // можно оставить пустыми
    public AudioClip portalSound;      // звук портала, можно не заполнять
    public float shieldTime = 5f;
    public float shipUpSpeed = 4.5f;     // скорость подъёма, пока кнопка зажата
    public float shipDownSpeed = 3.5f;   // скорость снижения, когда кнопка отпущена     // предел скорости снижения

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
            else if (shieldVisual) // последние 1,5 секунды мигает
                shieldVisual.SetActive(
                    shieldLeft > 1.5f || Mathf.Repeat(shieldLeft, 0.3f) > 0.15f);
        }

        if (Mode == PlayerMode.Ship)
        {
            // Самолёт: зажатая кнопка мыши или пробел — вверх, отпущенная — вниз.
            hold = Input.GetMouseButton(0) || Input.GetKey(KeyCode.Space);
            if (shipVisual) // наклон носа: -90 — прямо, -70 — вверх, -110 — вниз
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

    // Вызывается порталом: переключает шарик и самолёт.
    public void SetMode(PlayerMode newMode)
    {
        if (Mode == newMode) return;
        Mode = newMode;
        hold = false;

        // после переворота кубик мог висеть вверх ногами — выравниваем
        Vector3 scale = transform.localScale;
        scale.y = Mathf.Abs(scale.y);
        transform.localScale = scale;

        if (Mode == PlayerMode.Ship)
        {
            // высотой управляет скрипт, а не гравитация
            rb.gravityScale = 0f;
            col.size = new Vector2(0.9f, 0.6f); // хитбокс самолёта меньше кубика
            if (ballRenderer) ballRenderer.enabled = false;
            if (shipVisual) shipVisual.SetActive(true);
        }
        else
        {
            rb.gravityScale = ballGravity; // шарик всегда возвращается на пол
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
            Destroy(other.gameObject); // портал исчезает после использования
        }
        else if (other.TryGetComponent(out Obstacle _))
        {
            Play(hitSound);
            if (hasShield)
            {
                SetShield(false);
                // препятствие рассыпается, осколки уносит вместе с миром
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

    // Игрок рассыпается на пиксели и исчезает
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
