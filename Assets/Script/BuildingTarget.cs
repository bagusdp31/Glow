using UnityEngine;

public class BuildingTarget : MonoBehaviour
{
    [Header("Building Health")]
    public int maxHit = 10;
    private int currentHit = 0;

    [Header("Destroyed Sprite")]
    public Sprite destroyedSprite;
    public bool hideIfNoDestroyedSprite = true;

    private SpriteRenderer spriteRenderer;
    private bool isDestroyed = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (GameManager.instance != null)
        {
            GameManager.instance.UpdateHitText(currentHit, maxHit);
        }
    }

    public void TakeHit()
    {
        if (isDestroyed) return;

        currentHit++;

        if (GameManager.instance != null)
        {
            GameManager.instance.UpdateHitText(currentHit, maxHit);
        }

        if (currentHit >= maxHit)
        {
            DestroyBuilding();
        }
    }

    void DestroyBuilding()
    {
        isDestroyed = true;

        if (destroyedSprite != null)
        {
            spriteRenderer.sprite = destroyedSprite;
        }
        else if (hideIfNoDestroyedSprite)
        {
            spriteRenderer.enabled = false;
        }

        Collider2D buildingCollider = GetComponent<Collider2D>();

        if (buildingCollider != null)
        {
            buildingCollider.enabled = false;
        }

        if (GameManager.instance != null)
        {
            GameManager.instance.WinEnding();
        }
    }
}