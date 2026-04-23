using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    [Header("Audio")]
    [SerializeField] private AudioClip collectSound;
    [SerializeField] private AudioClip hitSound;

    private Rigidbody2D rb;
    private AudioSource audioSource;
    private Vector2 startPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        startPosition = rb.position;
    }

    void FixedUpdate()
    {
        // Input.GetAxis suporta teclado, WASD e joystick/controle nativamente
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector2 move = new Vector2(h, v);
        rb.MovePosition(rb.position + move.normalized * speed * Time.fixedDeltaTime);
    }

    public void Respawn()
    {
        rb.linearVelocity = Vector2.zero;
        rb.position = startPosition;
        PlaySound(hitSound);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("coletavel"))
        {
            PlaySound(collectSound);
            GameController.Collect();
            Destroy(other.gameObject);
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }
}
