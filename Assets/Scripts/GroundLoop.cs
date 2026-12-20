using UnityEngine;
using UnityEngine.Tilemaps;

public class GroundLoop : MonoBehaviour
{
    public Tilemap ground;

    private Tilemap left;
    private Tilemap right;
    private Camera cam;

    private float width;
    private float rightOffset;

    void Start()
    {
        cam = Camera.main;

        // 실제 타일맵의 크기 계산
        ground.CompressBounds();

        BoundsInt bounds = ground.cellBounds;

        float minX = ground.CellToWorld(bounds.min).x;
        float maxX = ground.CellToWorld(bounds.max).x;

        width = maxX - minX;
        rightOffset = maxX - ground.transform.position.x;

        // 기존 바닥과 복제된 바닥
        left = ground;
        right = Instantiate(ground, ground.transform.parent);

        right.name = "GroundCopy";
        right.transform.position =
            left.transform.position + Vector3.right * width;
    }

    void LateUpdate()
    {
        // 카메라 왼쪽 끝 위치
        float cameraLeft =
            cam.transform.position.x
            - cam.orthographicSize * cam.aspect;

        // 바닥이 화면 밖으로 나갔는지 확인
        if (left.transform.position.x + rightOffset <= cameraLeft)
        {
            left.transform.position =
                right.transform.position + Vector3.right * width;

            // 두 바닥의 역할 교환
            Tilemap temp = left;
            left = right;
            right = temp;
        }
    }
}