using UnityEngine;              // 1 Unity 기본 기능을 사용합니다
using UnityEngine.InputSystem;  // 2 새 Input System의 Mouse와 InputValue를 사용합니다

public class DestinationMover : MonoBehaviour
{
    public LayerMask detectLayer;       // 3 마우스 Raycast로 감지할 레이어입니다
    public float moveSpeed = 1f;        // 4 오브젝트가 1초에 이동하는 속도입니다
    public float rotateSpeed = 360f;    // 5 오브젝트가 1초에 회전하는 속도입니다

    private bool isPressed = false;     // 6 마우스 왼쪽 버튼이 눌려 있는지 저장합니다
    private Vector3 destination;        // 7 오브젝트가 이동할 목표 위치입니다
    private Quaternion toward;          // 8 오브젝트가 바라볼 목표 회전값입니다

    private void Start()                // 9 게임 시작 시 한 번 실행됩니다
    {
        destination = transform.position; // 10 처음 목적지를 현재 위치로 설정합니다
        toward = transform.rotation;      // 11 처음 회전값을 현재 회전값으로 설정합니다
    }

    public void OnPick(InputValue value) // 12 Input System의 Pick 액션이 실행될 때 호출됩니다
    {
        isPressed = value.isPressed;     // 13 마우스 버튼을 누르면 true, 떼면 false가 됩니다

        Debug.Log("마우스 왼쪽 버튼 " + isPressed); // 14 버튼 상태를 Console에 출력합니다
    }

    private void Update()                // 15 매 프레임마다 실행됩니다
    {
        if (isPressed == true)           // 16 마우스 왼쪽 버튼이 눌린 상태인지 확인합니다
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue()); // 17 마우스 위치에서 Ray를 만듭니다

            if (Physics.Raycast(ray, out RaycastHit hit, 100f, detectLayer)) // 18 Ray가 지정한 레이어에 닿았는지 확인합니다
            {
                destination = hit.point; // 19 Ray가 닿은 위치를 목적지로 저장합니다

                Vector3 direction = destination - transform.position; // 20 현재 위치에서 목적지까지의 방향을 계산합니다

                if (direction.sqrMagnitude > 0.001f) // 21 목적지와 현재 위치가 충분히 떨어져 있는지 확인합니다
                {
                    toward = Quaternion.LookRotation(direction.normalized, Vector3.up); // 22 목적지를 바라보는 회전값을 계산합니다
                }
            }
        }

        Vector3 position = Vector3.MoveTowards(
            transform.position,          // 23 현재 위치입니다
            destination,                 // 24 목표 위치입니다
            moveSpeed * Time.deltaTime   // 25 이동 속도입니다
        );

        Quaternion rotation = Quaternion.RotateTowards(
            transform.rotation,          // 26 현재 회전값입니다
            toward,                      // 27 목표 회전값입니다
            rotateSpeed * Time.deltaTime // 28 회전 속도입니다
        );

        transform.SetPositionAndRotation(position, rotation); // 29 계산된 위치와 회전을 적용합니다
    }
}