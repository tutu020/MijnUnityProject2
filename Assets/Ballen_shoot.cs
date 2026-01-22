using UnityEngine;

public class Ballen_shoot : MonoBehaviour
{
    public GameObject ballPrefab;
    public float shootForce = 10f;
    public float moveSpeed = 5f;

    void Update()
    {
        // bewegen
        float move = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * move * moveSpeed * Time.deltaTime);

        // schiet een bal af
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ShootBall();
        }
    }

    void ShootBall()
    {
        GameObject ball = Instantiate(ballPrefab, transform.position, Quaternion.identity);
        Rigidbody2D rb = ball.GetComponent<Rigidbody2D>();
        rb.AddForce(Vector2.up * shootForce, ForceMode2D.Impulse);
    }
}
