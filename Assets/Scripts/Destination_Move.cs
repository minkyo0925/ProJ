using System.Net.NetworkInformation;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class Destination_Move : MonoBehaviour
{

    public LayerMask detectLayer;       // 감지하고 싶은 레이어
    public float moveSpeed = 1f;        // 초당 이동 속도
    public float rotateSpeed = 360f;    // 초당 회전 속도

    private bool isPressed = false;     // 버튼이 눌려저 있는지 확인
    private Vector3 destination;        // 목적지
    private Quaternion toward;          // 목적지를 바라보는 방향


    // Attack 액션이 발동될 때 호출될 콜백함수
    public void OnPick(InputValue value)
    {
        isPressed = value.isPressed;
        Debug.Log($"마우스 왼쪽 버튼 => {isPressed}");
    }

    public void Update()
    {
        // 마우스 왼쪽 버튼이 눌러져 있는 상태에서만.
        if (isPressed)
        {
            // 카메라 시점 기준에서 마우스 포인터의 위치에 Ray를 생성함.
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

            // 생성된 Ray를 발사하여 그 위치를 확인.
            // 감지된 값을 RaycastHit 변수가 가지고 있음.
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, detectLayer))    // 특정 레이어만 반응하게 하고 싶으면 그 특정 레이어 값을 추가로 적어야 함.
            {
                destination = hit.point;    // 감지된 값을 방향변수에 저장.
                // 최종적으로 가야할 위치

                // 목적지 - 현재위치 => 목적지를 항한 벡터값.
                Vector3 direction = destination - transform.position;

                // 현재위치가 목적지와 조금이라도 달라졌다면 목적 방향에 대입함.
                if(Vector3.SqrMagnitude(direction) > 0.001f)
                {
                    // LookRotation : 방향 단위 벡터를 넣어주면
                    //                그 방향으로 회전해야 하는 회전값을 계산해서 알려줌.
                    toward = Quaternion.LookRotation(direction.normalized, Vector3.up);
                    // toward  : 최종적으로 바라봐야할 방향.
                }
            }
        }

        // 현재 위치에서 목표 위치를 향해 이동속도만큼 이동한 결과 위치를 계산해서 알려줌.
        Vector3 position = Vector3.MoveTowards(transform.position, destination, moveSpeed * Time.deltaTime);

        // 현재 위치에서 목표 위치를 향해 회전속도만큼 회전한 결과 방향을 계산해서 알려줌.
        Quaternion rotation = Quaternion.RotateTowards(transform.rotation, toward, rotateSpeed * Time.deltaTime);

        // 이동할 위치와 방향으로 적용
        //transform.position = position;
        //transform.position = position;
        transform.SetPositionAndRotation(position, rotation);

    }
}
