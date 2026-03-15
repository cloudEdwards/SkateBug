using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine;
using System;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool isGrounded = false;
    public bool isStopped = false;
    public SurfaceEffector2D surfaceEffector2D;
    public ParticleSystem crashParticleSystem;
    public ParticleSystem moveParticleSystem;
    public Gradient moveGradient;
    public Gradient speedGradient;
    public Slider ollieSlider;
    [SerializeField] private float olliePopForce = 1f;
    [SerializeField] private float ollieStartTimer = 100;
    private float ollieInitStartTime;
    [SerializeField] private float skatePush = 0.1f;
    [SerializeField] private float downhillSpeed = 20f;
    [SerializeField] private float downhillAccel = 0.01f;
    [SerializeField] private float torque = 1f;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ollieInitStartTime = ollieStartTimer;
    }

    // Update is called once per frame
    void Update()
    {
        if (isGrounded) {
            var trailModule = moveParticleSystem.trails;
            if (Input.GetKey(KeyCode.Space)) {
                // push skateboard
                rb.AddForce(rb.velocity * skatePush);
                trailModule.colorOverTrail = speedGradient;
            } else {
                trailModule.colorOverTrail = moveGradient;
            }

            // moving downhill speeds you up
            if (rb.velocity.y < -0.1) {
                surfaceEffector2D.speed += downhillAccel * Mathf.Abs(rb.velocity.y);
            } 
        } else { // not grounded
            if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) {
                rb.AddTorque(torque);
            } else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) {
                rb.AddTorque(torque * -1);
            }

            moveParticleSystem.Stop();
            surfaceEffector2D.speed = downhillSpeed;
        }

        if (isStopped) {
            surfaceEffector2D.speed = 0f;
        }


        // reset timer when direction key is released
        if (Input.GetKeyUp(KeyCode.LeftArrow) || Input.GetKeyUp(KeyCode.A) || Input.GetKeyUp(KeyCode.RightArrow) || Input.GetKeyUp(KeyCode.D)) {
            ollieStartTimer = ollieInitStartTime;
        }
    }

    void FixedUpdate()
    {
        // begin Ollie
        if (isGrounded) {
            if (ollieStartTimer > 0 && (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))) {
                ollieStartTimer --;
                rb.AddTorque(torque * 4);
            } else if (ollieStartTimer <= 0 && (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))) {
                Debug.Log("olliePop");
                // do ollie pop 
                rb.AddForce(Vector2.up * olliePopForce, ForceMode2D.Impulse);
                // reset timer
                ollieStartTimer = ollieInitStartTime;
                isGrounded = false;
            }
        }

        ollieSlider.value = ollieStartTimer > 0 ? 1 * (ollieStartTimer / ollieInitStartTime) : 0;
    }

    private void OnCollisionEnter2D(Collision2D other) {
        if (other.gameObject.CompareTag("Ground")) {
            isGrounded = true;

            if (! isStopped) {
                moveParticleSystem.Play();
            }
        }
    }

    private void OnCollisionExit2D(Collision2D other) {
        if (other.gameObject.CompareTag("Ground")) {
            isGrounded = false;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Ground")) {
            isStopped = true;
            crashParticleSystem.Play();
            surfaceEffector2D.speed = 0f;
            moveParticleSystem.Stop();
            Invoke("Crash", 1f);

            // StartCoroutine(CrashDelay());
        }
    }

    IEnumerator CrashDelay() {
        while (true) {
            yield return new WaitForSeconds(5);

            Crash();
        }
    }

    public void Crash()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
