using UnityEngine;

public class BackgroundLoop : MonoBehaviour
{
    public Transform background2;
    public float speed = 0.5f;

    private float width;
    private float startX;
    private float offset;

    void Start()
    {
        width = GetComponent<SpriteRenderer>().bounds.size.x;
        startX = transform.position.x;
    }

    void Update()
    {
        offset = Mathf.Repeat(
    offset + speed
    * GameManager.SpeedMultiplier
    * Time.deltaTime,
    width
);

        transform.position = new Vector3(
            startX - offset,
            transform.position.y,
            transform.position.z
        );

        background2.position = transform.position
            + Vector3.right * width;
    }
}