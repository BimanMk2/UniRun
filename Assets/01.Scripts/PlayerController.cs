using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public AudioClip deathClip;// 사망 시 재생할 오디오 클립
    public float jumpForce = 700f; // 점프 힘

    private int jumpCount = 0; // 누적 점프횟수
    private bool isGrounded = fals       e; // 바닥에 닿았는지를 확인
    private bool isDead = false; // 사망을 확인

    private Rigidbody2D playerRigidbody; // 사용할 리지디바디 컴포넌트
    private Animator animator; // 사용할 애니메이터 컴포넌트
    private AudioSource playerAudio;//사용할 오디오 소스

    void Start()
    {// 게임 오브젝트로부터 사용할 컴포넌트들을 가져와 변수에 할당
     playerRigidbody = GetComponent<Rigidbody2D>();
     animator = GetComponent<Animator>();
     playerAudio = GetComponent<AudioSource>();
        
    }

    

    void Update()
    {
        if (isDead)
        {
            return;
            // 사망 시 처리를 더 이상 진행하지 않고 종료
        }

        if (Input.GetMouseButtonDown(0) && jumpCount < 2)
        {
            jumpCount++;
            // 점프횟수 추가
            playerRigidbody.linearVelocity = Vector2.zero;
            // 점프 직전에 속도를 순간적으로 x0 y0 으로 변경
            playerRigidbody.AddForce(new Vector2(0, jumpForce));
            //리지드바디에 위쪽으로 힘을 추가
            playerAudio.Play();
            //오디오 소스 재생
        }
        else if (Input.GetMouseButtonUp(0) && playerRigidbody.linearVelocity.y>0)
        {
            playerRigidbody.linearVelocity = playerRigidbody.linearVelocity * 0.5f;
            //마우스 왼쪽 버튼에서 손을 떼는 순간 && 속도의 y값이 양수라면(위로 상승)
            //현재 속도를 절반으로 변경
        }
        animator.SetBool("Grounded", isGrounded);
        //애니메이터의 그라운드 파라미터를 isGrounded로 변경
    }

    private void Die() // 사망처리 메서드
    {
        animator.SetTrigger("Die");
        // 애니메이터의 Die 트리거 파라미터를 작동
        playerAudio.clip = deathClip;
        // 오디오 소스에 할당된 오디오 클립을 deathClip 으로 변경
        playerAudio.Play();
        //사망 효과음 발동
        playerRigidbody.linearVelocity = Vector2.zero;
        // 속도를 0으로 작동
        isDead = true;
        //사망 상태를 true 변경
    
    }

    

    private void OnTriggerEnter2D(Collider2D collision)
        //트리거 콜라이더를 가진 장애물과의 충돌 감지
    {
        if (collision.tag == "DEAD" && !isDead)
        //충돌한 상대방 태의가 DEAD이며 아직 사망상태가 아니라면 실행
        {

            Die();
        }
    }
    private void OnCollisionEnter2D(Collision collision)
    {
        
    }
    private void OnCollisionExit2D(Collision collision)
    {
        
    }

}
