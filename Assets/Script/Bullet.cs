using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 8f;
    public float destroyX = 12f;

    void Update()
    {
        transform.position += Vector3.right * speed * Time.deltaTime;

        if (transform.position.x >= destroyX)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Building"))
        {
            BuildingTarget building = collision.GetComponent<BuildingTarget>();

            if (building != null)
            {
                building.TakeHit();
            }

            Destroy(gameObject);
        }
    }
}