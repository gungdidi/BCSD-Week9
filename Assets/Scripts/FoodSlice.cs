using UnityEngine;

public class FoodSlice : MonoBehaviour
{
    public void Slice()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Sprite sprite = sr.sprite;

        Rect rect = sprite.rect;
        float half = Mathf.Floor(rect.width / 2f);

        // 왼쪽 조각
        CreatePiece(sr, new Rect(
            rect.x, rect.y, half, rect.height
        ), new Vector2(1f, 3f), 360f);

        // 오른쪽 조각
        CreatePiece(sr, new Rect(
            rect.x + half, rect.y,
            rect.width - half, rect.height
        ), new Vector2(3.5f, 2.5f), -360f);
    }

    void CreatePiece(
        SpriteRenderer source,
        Rect rect,
        Vector2 velocity,
        float spin)
    {
        GameObject piece = new GameObject("FoodPiece");

        piece.transform.position = transform.position;
        piece.transform.localScale = transform.lossyScale;

        SpriteRenderer sr = piece.AddComponent<SpriteRenderer>();

        Sprite sliceSprite = Sprite.Create(
            source.sprite.texture,
            rect,
            new Vector2(0.5f, 0.5f),
            source.sprite.pixelsPerUnit
        );

        sr.sprite = sliceSprite;
        sr.sharedMaterial = source.sharedMaterial;
        sr.sortingOrder = 2;

        Rigidbody2D rb = piece.AddComponent<Rigidbody2D>();

        rb.gravityScale = 1.5f;
        rb.linearVelocity = velocity;
        rb.angularVelocity = spin;

        Destroy(piece, 0.6f);
        Destroy(sliceSprite, 0.7f);
    }
}