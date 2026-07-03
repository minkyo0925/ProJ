using UnityEngine; // 1 Unity 기본 기능을 사용합니다

public class Move : MonoBehaviour
{
    public Transform[] positions; // 2 이동할 위치들을 배열로 저장합니다
    public float speed = 5f;      // 3 오브젝트가 이동하는 속도입니다
    public float rotateSpeed = 360f; // 4 오브젝트가 목적지를 바라보며 회전하는 속도입니다

    public int destination = 1;   // 5 이동할 목적지 번호입니다 1이면 배열의 두 번째 위치입니다

    private bool isMoving = true; // 6 현재 이동 중인지 확인하는 변수입니다

    private void Update()         // 7 매 프레임마다 실행됩니다
    {
        if (isMoving == false)    // 8 이미 목적지에 도착했는지 확인합니다
        {
            return;               // 9 도착했다면 더 이상 이동하지 않습니다
        }

        if (positions.Length <= destination) // 10 목적지 번호가 배열 범위를 넘는지 확인합니다
        {
            Debug.LogError("positions 배열에 목적지가 없습니다"); // 11 배열 설정 오류를 알려줍니다
            return;                         // 12 오류가 있으면 이동하지 않습니다
        }

        Vector3 targetPosition = positions[destination].position; // 13 현재 이동해야 할 목적지 위치를 저장합니다

        Vector3 direction = targetPosition - transform.position; // 14 현재 위치에서 목적지까지의 방향을 구합니다

        direction.y = 0f; // 15 위아래 방향 회전을 막고 좌우 회전만 하도록 y값을 0으로 만듭니다

        if (direction.sqrMagnitude > 0.001f) // 16 목적지 방향이 너무 짧지 않은지 확인합니다
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction.normalized); // 17 목적지를 바라보는 회전값을 만듭니다

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,                 // 18 현재 오브젝트의 회전값입니다
                targetRotation,                     // 19 목적지를 바라보는 목표 회전값입니다
                rotateSpeed * Time.deltaTime        // 20 프레임과 상관없이 일정한 속도로 회전합니다
            );
        }

        transform.position = Vector3.MoveTowards(
            transform.position,                 // 21 현재 오브젝트 위치입니다
            targetPosition,                     // 22 이동할 목적지 위치입니다
            speed * Time.deltaTime              // 23 프레임과 상관없이 일정한 속도로 이동합니다
        );

        if (Vector3.Distance(transform.position, targetPosition) < 0.01f) // 24 목적지에 거의 도착했는지 확인합니다
        {
            destination++; // 25 다음 목적지 번호로 이동합니다

            if (destination >= positions.Length) // 26 마지막 목적지까지 갔는지 확인합니다
            {
                isMoving = false; // 27 마지막 목적지에 도착했으므로 이동을 멈춥니다
            }
        }
    }

    public void SetRoute(Transform[] routes) // 28 외부에서 이동 경로 배열을 새로 넣을 때 사용하는 함수입니다
    {
        positions = routes; // 29 전달받은 경로 배열을 positions에 저장합니다
    }
}