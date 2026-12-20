using UnityEngine;
using System.Collections;

public class FoodSpawner : MonoBehaviour
{
    public GameObject foodPrefab;
    public Sprite[] foodSprites;
    public float spawnInterval = 2f;

    IEnumerator Start()
    {
        while (true)
        {
            SpawnFood();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnFood()
    {
        GameObject food = Instantiate(
            foodPrefab, transform.position, Quaternion.identity
        );

        // 무작위 음식 이미지 선택
        if (foodSprites.Length > 0)
        {
            int index = Random.Range(0, foodSprites.Length);

            food.GetComponent<SpriteRenderer>().sprite =
                foodSprites[index];
        }

        // 생성된 지 10초가 지난 음식 제거
        Destroy(food, 10f);
    }
}