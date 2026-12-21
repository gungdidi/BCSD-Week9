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

    [Header("Double Hit Food")]
    public Sprite doubleHitSprite;
    public float bounceDistance = 1.4f;
    public float bounceOutTime = 0.15f;
    public float bounceReturnSpeed = 3f;
    public float bounceHeight = 0.3f;

    private Vector3 bounceOrigin;

    private GameObject pendingFood;
    private float firstHitTime;
    private bool firstPerfect;
    private bool secondReady;

    public Animator playerAnimator;

    void LateUpdate()
    {
        if (gameManager.IsGameOver || Time.timeScale == 0f)
            return;

        // 두 번째 공격 대기 중
        if (pendingFood != null)
        {
            HandleDoubleHit();
            return;
        }

        GameObject[] foods =
            GameObject.FindGameObjectsWithTag("Food");

        GameObject target = null;
        float minDistance = float.MaxValue;

        foreach (GameObject food in foods)
        {
            float distance =
                food.transform.position.x - attackPoint.position.x;

            if (distance < -goodRange)
            {
                gameManager.Miss(true);
                Destroy(food);

                if (gameManager.IsGameOver)
                    return;

                continue;
            }

            float absDistance = Mathf.Abs(distance);

            if (absDistance < minDistance)
            {
                minDistance = absDistance;
                target = food;
            }
        }

        if (!AttackPressed())
            return;

        SpawnSlash();

        if (target != null && minDistance <= goodRange)
        {
            bool perfect = minDistance <= perfectRange;

            SpriteRenderer sr =
                target.GetComponent<SpriteRenderer>();

            // 특수 식재료라면 두 번째 공격 대기
            if (doubleHitSprite != null &&
                sr.sprite == doubleHitSprite)
            {
                StartDoubleHit(target, perfect);
            }
            else
            {
                CompleteFood(target, perfect);
            }
        }
        else
        {
            gameManager.Whiff();
        }
    }

    void StartDoubleHit(GameObject food, bool perfect)
    {
        pendingFood = food;
        firstPerfect = perfect;
        firstHitTime = Time.time;
        secondReady = false;

        // 식재료를 판정 위치에 잠시 고정
        food.GetComponent<Movement2D>().enabled = false;

        Vector3 pos = food.transform.position;
        pos.x = attackPoint.position.x;
        food.transform.position = pos;
        bounceOrigin = pos;

        food.GetComponent<SpriteRenderer>().color =
            Color.yellow;

        gameManager.judgmentText.text = "1/2 - WAIT!";
        gameManager.judgmentText.color = Color.yellow;

        gameManager.sfxSource.PlayOneShot(
            gameManager.goodSound
        );

        hitEffect.transform.position = food.transform.position;
        hitEffect.Play();

        hitFeedback.PlayHit(false);
    }

    void HandleDoubleHit()
    {
        float elapsed = (Time.time - firstHitTime)
    * GameManager.SpeedMultiplier;

        Vector3 pos = bounceOrigin;

        // 오른쪽으로 빠르게 튕겨 나가는 과정
        if (elapsed < bounceOutTime)
        {
            float t = elapsed / bounceOutTime;

            pos.x += Mathf.Lerp(
                0f, bounceDistance, t
            );
        }

        // 다시 플레이어 쪽으로 이동
        else
        {
            float returnTime = elapsed - bounceOutTime;

            pos.x += bounceDistance
                - returnTime * bounceReturnSpeed;
        }

        // 살짝 위로 튀어 오르는 연출
        float totalTime = bounceOutTime
            + bounceDistance / bounceReturnSpeed;

        float arc = Mathf.Clamp01(elapsed / totalTime);

        pos.y += Mathf.Sin(arc * Mathf.PI)
            * bounceHeight;

        pendingFood.transform.position = pos;

        float distance = pos.x - attackPoint.position.x;

        bool returning = elapsed >= bounceOutTime;

        // 돌아온 수박을 놓친 경우
        if (returning && distance < -goodRange)
        {
            FailDoubleHit();
            return;
        }

        bool inRange = returning
            && Mathf.Abs(distance) <= goodRange;

        // 두 번째 판정 영역에 들어왔을 때
        if (inRange && !secondReady)
        {
            secondReady = true;

            pendingFood.GetComponent<SpriteRenderer>().color =
                Color.white;

            gameManager.judgmentText.text = "HIT AGAIN!";
            gameManager.judgmentText.color = Color.green;
        }

        if (!AttackPressed())
            return;

        SpawnSlash();

        // 타이밍을 놓친 공격
        if (!inRange)
        {
            gameManager.Whiff();
            return;
        }

        bool perfect = firstPerfect
            && Mathf.Abs(distance) <= perfectRange;

        GameObject food = pendingFood;
        pendingFood = null;

        CompleteFood(food, perfect);
    }

    void FailDoubleHit()
    {
        Destroy(pendingFood);
        pendingFood = null;

        gameManager.Miss(true);
    }

    void CompleteFood(GameObject food, bool perfect)
    {
        if (perfect)
            gameManager.Perfect();
        else
            gameManager.Good();

        hitEffect.transform.position = food.transform.position;
        hitEffect.Play();

        food.GetComponent<FoodSlice>().Slice();
        Destroy(food);

        hitFeedback.PlayHit(perfect);
    }

    void SpawnSlash()
    {
        // 요리사 공격 애니메이션 실행
        if (playerAnimator != null)
            playerAnimator.SetTrigger("Attack");

        // 기존 베기 이펙트 생성
        GameObject slash = Instantiate(
            slashPrefab,
            attackPoint.position,
            Quaternion.identity
        );

        Destroy(slash, 0.4f);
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