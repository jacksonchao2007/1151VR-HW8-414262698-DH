using UnityEngine;
using UnityEngine.SceneManagement; // 場景切換必要命名空間

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rigid2D;
    Animator animator;
    float jumpForce = 680.0f;
    float walkForce = 30.0f;
    float maxWalkSpeed = 2.0f;

    void Start()
    {
        this.rigid2D = GetComponent<Rigidbody2D>();
        this.animator = GetComponent<Animator>();
    }

    void Update()
    {
        // 1. Space 鍵跳躍（僅在垂直速度接近 0 時允許跳躍，避免空中無限連跳）
        if (Input.GetKeyDown(KeyCode.Space) && Mathf.Abs(this.rigid2D.linearVelocity.y) < 0.01f)
        {
            this.rigid2D.AddForce(transform.up * this.jumpForce);
        }

        // 2. 左右方向鍵移動
        int key = 0;
        if (Input.GetKey(KeyCode.RightArrow)) key = 1;
        if (Input.GetKey(KeyCode.LeftArrow)) key = -1;

        float speedx = Mathf.Abs(this.rigid2D.linearVelocity.x);

        if (speedx < this.maxWalkSpeed)
        {
            this.rigid2D.AddForce(transform.right * key * this.walkForce);
        }

        // 3. 角色翻轉（localScale.x = ±1）
        if (key != 0)
        {
            transform.localScale = new Vector3(key, 1, 1);
        }

        // 4. 更新動畫參數
        this.animator.SetFloat("Speed", speedx);
    }

    // 5. 碰觸終點旗（Trigger）切換至過關場景
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "flag")
        {
            SceneManager.LoadScene("ClearScene");
        }
    }
}