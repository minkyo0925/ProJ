using UnityEditorInternal;
using UnityEngine;
using UnityEngine.InputSystem;

public class Mover : MonoBehaviour
{
    public Rigidbody rb;
    public Vector2 direction;       // 이동할 방향
    public float moveSpeed = 1f;    // 이동 속도

    public void Start()
    {
        rb = GetComponent<Rigidbody>();
    }


    public void OnMove( InputValue value )
    {
        direction = value.Get<Vector2>();       // Vectros 2 = InputSystem => actor => move의 control Type이 vector2로 되어있어서 그런거임.
        Debug.Log($"방향값 = {direction}, 속도 = {moveSpeed}");
    }

    public void FixedUpdate()       // update = 항상 균등한 화질이 나오기어려워서, 정확한 값이 안 나옴.    
    {                               // fixedupdate = 일정시간 안에  << 물어보기. >>

        Vector3 move;
        move.x = direction.x;       // x축은 x축 그대로.
        move.y = 0;                 // y은 고정
        move.z = direction.y;       // y 축을 z 축으로 바꿔줘야함.
        rb.MovePosition( rb.position + move * moveSpeed * Time.deltaTime );  // 지정 위치로 움직이게 하는 함수. ( 방향과 거리 )
                                          //이걸 안 넣으면 속도 조절이 안되서 너무 빨라짐.
    }
}
