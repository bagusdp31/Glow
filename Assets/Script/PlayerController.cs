using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float minX = -8f;
    public float maxX = 2f;
    public float minY = -4f;
    public float maxY = 4f;

    [Header("Throw Setting")]
    public GameObject bulletPrefab;
    public Transform bulletSpawnPoint;
    public float throwDelay = 0.25f;

    [Header("Run Ending")]
    public float runSpeed = 4f;
    public float leftLimitX = -10f;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private bool canThrow = true;
    private bool isRunningLeft = false;

    void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (GameManager.instance != null && GameManager.instance.IsGameEnded)
        {
            if (isRunningLeft)
            {
                RunToLeft();
            }

            return;
        }

        MovePlayer();

        if (canThrow && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)))
        {
            StartCoroutine(ThrowBullet());
        }
    }

    void MovePlayer()
    {
        float moveX = Input.GetAxisRaw("Horizontal");

        transform.position += Vector3.right * moveX * moveSpeed * Time.deltaTime;

        float clampedX = Mathf.Clamp(transform.position.x, minX, maxX);

        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }

    IEnumerator ThrowBullet()
    {
        canThrow = false;

        if (animator != null)
        {
            animator.SetTrigger("Throw");
        }

        yield return new WaitForSeconds(throwDelay);

        if (bulletPrefab != null && bulletSpawnPoint != null)
        {
            Instantiate(bulletPrefab, bulletSpawnPoint.position, Quaternion.identity);
        }

        yield return new WaitForSeconds(0.35f);

        canThrow = true;
    }

    public void StartRunLeft()
    {
        isRunningLeft = true;

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = true;
        }

        if (animator != null)
        {
            animator.SetBool("RunLeft", true);
        }
    }

    void RunToLeft()
    {
        transform.position += Vector3.left * runSpeed * Time.deltaTime;

        if (transform.position.x <= leftLimitX)
        {
            isRunningLeft = false;
        }
    }
}