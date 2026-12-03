using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private Transform collectibles;
    [SerializeField] private GameObject enemy;
    [SerializeField] private TMP_Text countText;
    [SerializeField] private TMP_Text resultText;

    private Rigidbody body;
    private Vector2 movement;
    private int count;
    private int total;
    private bool finished;

    private void Start()
    {
        body = GetComponent<Rigidbody>();
        total = collectibles.childCount;
        ShowCount();
        resultText.transform.parent.gameObject.SetActive(false);
    }

    private void OnMove(InputValue value)
    {
        movement = value.Get<Vector2>();
    }

    private void FixedUpdate()
    {
        if (!finished)
            body.AddForce(new Vector3(movement.x, 0f, movement.y) * speed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (finished || !other.CompareTag("PickUp") || !other.gameObject.activeSelf)
            return;

        other.gameObject.SetActive(false);
        count++;
        ShowCount();

        if (count == total)
        {
            finished = true;
            Destroy(enemy);
            ShowResult("You Win!");
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (finished || !collision.gameObject.CompareTag("Enemy"))
            return;

        finished = true;
        ShowResult("You Lose!");
        Destroy(gameObject);
    }

    private void ShowCount() => countText.text = $"Count: {count} / {total}";

    private void ShowResult(string message)
    {
        resultText.text = message;
        resultText.transform.parent.gameObject.SetActive(true);
    }
}

