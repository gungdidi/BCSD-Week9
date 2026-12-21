using UnityEngine;
using System.Collections;

public class FoodSpawner : MonoBehaviour
{
    public GameObject foodPrefab;
    public Sprite[] foodSprites;
    public float spawnInterval = 2f;

    [Header("Banana Rush")]
    public Sprite bananaSprite;
    public int bananaCount = 4;
    public float bananaInterval = 0.3f;

    IEnumerator Start()
    {
        while (true)
        {
            Sprite selectedSprite = null;

            if (foodSprites.Length > 0)
            {
                int index = Random.Range(0, foodSprites.Length);
                selectedSprite = foodSprites[index];
            }

            // 바나나가 선택되면 연속 생성
            if (bananaSprite != null &&
                selectedSprite == bananaSprite)
            {
                for (int i = 0; i < bananaCount; i++)
                {
                    SpawnFood(bananaSprite);

                    if (i < bananaCount - 1)
                    {
                        yield return new WaitForSeconds(
                            bananaInterval / GameManager.SpeedMultiplier
                        );
                    }
                }
            }

            // 일반 식재료는 한 개만 생성
            else
            {
                SpawnFood(selectedSprite);
            }

            yield return new WaitForSeconds(
    spawnInterval / GameManager.SpeedMultiplier
);
        }
    }

    void SpawnFood(Sprite sprite)
    {
        GameObject food = Instantiate(
            foodPrefab,
            transform.position,
            Quaternion.identity
        );

        if (sprite != null)
        {
            food.GetComponent<SpriteRenderer>().sprite = sprite;
        }

        Destroy(food, 10f);
    }
}