using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlayerAttack : MonoBehaviour
{
    public Transform attackPoint;
    public GameManager gameManager;
    public ParticleSystem hitEffect;
    public float perfectRange = 0.2f;
    public float goodRange = 0.65f;
    public GameObject slashPrefab;
    public HitFeedback hitFeedback;

    void LateUpdate()
    {
        if (gameManager.IsGameOver || Time.timeScale == 0f) return;

        GameObject[] foods =
            GameObject.FindGameObjectsWithTag("Food");

        GameObject target = null;
        float minDistance = float.MaxValue;

        foreach (GameObject food in foods)
        {
            float distance =
                food.transform.position.x - attackPoint.position.x;

            // 식재료를 놓쳤을 경우에만 Miss
            if (distance < -goodRange)
            {
                gameManager.Miss(true);
                Destroy(food);

                if (gameManager.IsGameOver)
                    return;

                continue;
            }

            // 가장 가까운 음식 찾기
            float absDistance = Mathf.Abs(distance);

            if (absDistance < minDistance)
            {
                minDistance = absDistance;
                target = food;
            }
        }

        // 공격 입력이 없다면 종료
        if (!AttackPressed())
            return;

        GameObject slash = Instantiate(
            slashPrefab,
            attackPoint.position,
            Quaternion.identity
        );

        Destroy(slash, 0.4f);

        // Perfect 판정
        if (target != null && minDistance <= perfectRange)
        {
            gameManager.Perfect();

            hitEffect.transform.position = target.transform.position;
            hitEffect.Play();

            target.GetComponent<FoodSlice>().Slice();
            Destroy(target);

            hitFeedback.PlayHit(true);
        }

        // Good 판정
        else if (target != null && minDistance <= goodRange)
        {
            gameManager.Good();

            hitEffect.transform.position = target.transform.position;
            hitEffect.Play();

            target.GetComponent<FoodSlice>().Slice();
            Destroy(target);

            hitFeedback.PlayHit(false);
        }

        // 헛스윙은 별도로 처리하지 않음
        else
        {
            gameManager.Whiff();
        }
    }

    bool AttackPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return
            (Keyboard.current != null &&
             Keyboard.current.spaceKey.wasPressedThisFrame)
            ||
            (Mouse.current != null &&
             Mouse.current.leftButton.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.Space)
            || Input.GetMouseButtonDown(0);
#endif
    }
}