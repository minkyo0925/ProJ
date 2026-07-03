using UnityEngine;             // 1 Unity 기본 기능을 사용합니다
using UnityEngine.InputSystem; // 2 새 Input System의 InputValue를 사용합니다

public class Transform_Move : MonoBehaviour
{
    public Vector2 input;              // 3 Move 액션에서 받은 방향값을 저장합니다

    public float moveSpeed = 1f;       // 4 오브젝트가 1초에 이동하는 속도입니다
    public float rotateSpeed = 360f;   // 5 오브젝트가 1초에 회전하는 속도입니다

    public bool canRotate = false;     // 6 true면 회전 이동 방식, false면 자유 이동 방식입니다

    public void OnMove(InputValue value) // 7 Move 입력이 들어오면 실행되는 함수입니다
    {
        input = value.Get<Vector2>();    // 8 키보드나 조이스틱 입력값을 Vector2로 받아옵니다
    }

    void Update()                        // 9 매 프레임마다 반복 실행됩니다
    {
        if (canRotate == true)           // 10 회전 이동 방식을 사용할지 확인합니다
        {
            transform.Rotate(
                Vector3.up * rotateSpeed * Time.deltaTime
            );                           // 11 Y축 기준으로 계속 회전합니다

            transform.Translate(
                new Vector3(0f, 0f, input.y) * moveSpeed * Time.deltaTime
            );                           // 12 앞뒤 방향으로만 이동합니다
        }
        else                             // 13 회전 이동 방식을 사용하지 않는 경우입니다
        {
            transform.Translate(
                new Vector3(input.x, 0f, input.y) * moveSpeed * Time.deltaTime
            );                           // 14 입력한 x z 방향으로 이동합니다
        }
    }
}