using UnityEngine;              // 1 Unity 기본 기능을 사용합니다
using UnityEngine.InputSystem;  // 2 새 Input System의 마우스 입력을 사용합니다

public class DragonRightClickMove : MonoBehaviour
{
    public LayerMask groundLayer;       // 3 우클릭으로 감지할 바닥 레이어입니다
    public float moveSpeed = 30f;        // 4 드래곤 이동 속도입니다
    public float rotateSpeed = 3600f;    // 5 드래곤 회전 속도입니다
    public float stopDistance = 0.1f;   // 6 목적지에 거의 도착했다고 판단할 거리입니다

    private Vector3 destination;        // 7 드래곤이 이동할 목표 위치입니다
    private bool hasDestination = false; // 8 이동할 목적지가 있는지 확인합니다

    void Start()                        // 9 게임 시작 시 한 번 실행됩니다
    {
        destination = transform.position; // 10 처음 목적지는 현재 위치로 설정합니다
    }

    void Update()                       // 11 매 프레임마다 반복 실행됩니다
    {
        if (Mouse.current.rightButton.wasPressedThisFrame) // 12 마우스 오른쪽 버튼을 눌렀는지 확인합니다
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue()); // 13 카메라에서 마우스 위치 방향으로 Ray를 만듭니다

            if (Physics.Raycast(ray, out RaycastHit hit, 1000f, groundLayer)) // 14 Ray가 바닥 레이어에 닿았는지 확인합니다
            {
                destination = hit.point;              // 15 Ray가 닿은 위치를 목적지로 저장합니다
                destination.y = transform.position.y; // 16 드래곤이 위아래로 뜨거나 내려가지 않게 Y값을 유지합니다

                hasDestination = true;                // 17 이동할 목적지가 생겼다고 표시합니다

                Debug.Log("이동 목적지 " + destination); // 18 클릭한 위치를 Console에 출력합니다
            }
        }

        if (hasDestination == true)      // 19 이동할 목적지가 있는지 확인합니다
        {
            Vector3 direction = destination - transform.position; // 20 현재 위치에서 목적지까지의 방향을 계산합니다
            direction.y = 0f;            // 21 위아래 방향은 제외하고 평면 방향만 사용합니다

            if (direction.magnitude <= stopDistance) // 22 목적지에 거의 도착했는지 확인합니다
            {
                hasDestination = false;  // 23 도착했으므로 이동을 멈춥니다
                return;                  // 24 아래 이동 코드를 실행하지 않습니다
            }

            Quaternion targetRotation = Quaternion.LookRotation(direction.normalized, Vector3.up); // 25 목적지를 바라보는 회전값을 계산합니다

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,                  // 26 현재 회전값입니다
                targetRotation,                      // 27 목표 회전값입니다
                rotateSpeed * Time.deltaTime         // 28 초당 회전 속도입니다
            );

            transform.position = Vector3.MoveTowards(
                transform.position,                  // 29 현재 위치입니다
                destination,                         // 30 목표 위치입니다
                moveSpeed * Time.deltaTime           // 31 초당 이동 속도입니다
            );
        }
    }
}