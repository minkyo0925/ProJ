using UnityEngine;
using UnityEngine.InputSystem;

public class Transform_Move2 : MonoBehaviour
{
    public Vector2 input;               // 인풋 시스템의 move 액션의 값을 저장할 Vector2의 변수

    public float moveSpeed = 1f;        // 초당 이동 속도
    public float rotateSpeed = 360f;    // 초당 회전 속도

    public bool canRotate = false;      // 회전을 적용할지 말지의 여부값




    // Move 액션의 콜백 함수( 콜백 : 특정 상황에 호출될 함수를 미리 지정해놓으면 그 상황이 발동될 때 호출되는 함수. )

    public void OnMove(InputValue value)
    {
        input = value.Get<Vector2>();
    }

    public void Update()
    {
        if (canRotate)
        {
            // Rotate : 현재 회전값에서 회전하고 싶은 방향으로 회전시켜주는 함수.
            // 기본값은 해당 게임오브젝트가 바라보는 회전값.
            transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime/*, Space.World*/);
            // up 머리를 기준축으로 회전속도 * 초당 속도 계산값




            // 특정 방향으로 원하는 속도로 이동하고 싶을 때 사용하는 함수
            // Translate 함수 : 헌재위치에서 이동 방향 * 이동 거리로 이동시켜주는 함수.
            // 기본값은 해당 게임오브젝트 기준으로 이동함.
            transform.Translate(new Vector3(0f, 0f, input.y) * moveSpeed * Time.deltaTime);
        }
        else
        {

            // 특정 방향으로 원하는 속도로 이동하고 싶을 때 사용하는 함수
            // Translate 함수 : 헌재위치에서 이동 방향 * 이동 거리로 이동시켜주는 함수.
            // 기본값은 해당 게임오브젝트 기준으로 이동함.
            transform.Translate(new Vector3(input.x, 0f, input.y) * moveSpeed * Time.deltaTime);
        }


    }


}
