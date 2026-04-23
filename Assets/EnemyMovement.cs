using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 2f;
    public float patrolDistance = 3f;
    public bool moveVertical = false;

    private Vector3 startPosition;
    private int direction = 1;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        Vector3 axis = moveVertical ? Vector3.up : Vector3.right;
        transform.Translate(axis * direction * speed * Time.deltaTime);

        float dist = moveVertical
            ? transform.position.y - startPosition.y
            : transform.position.x - startPosition.x;

        if (Mathf.Abs(dist) >= patrolDistance)
            direction *= -1;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameController.LoseLife();
            other.GetComponent<PlayerMovement>()?.Respawn();
        }
    }
}
