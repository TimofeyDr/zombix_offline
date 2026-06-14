using System.Collections;
using TMPro;
using UnityEngine;

namespace Player
{
    public class Movement : MonoBehaviour
    {
        public FloatingJoystick joystick;
        [SerializeField] private float deadZone = 0.1f;
        public float speed = 7f;

        private Rigidbody2D rb;

        [SerializeField] private float timeRoll = 5f;
        private float currectTimeRoll = 0f;
        public bool isRolling = false;

        public Vector2 MoveInput { get; private set; }

        private void Start()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            if (currectTimeRoll > 0f)
            {
                currectTimeRoll -= Time.deltaTime;
            }

            Vector2 input = new Vector2(joystick.Horizontal, joystick.Vertical);
            if (input.magnitude < deadZone)
            {
                if (Application.isEditor) input = GetLegacyInput();
            }

            if (input != Vector2.zero)
            {
                Vector2 direction = input.normalized;
                float currentSpeed = speed;

                if (isRolling) currentSpeed *= 1.5f; // speed up for roll

                Vector2 move = direction * currentSpeed * Time.fixedDeltaTime;
                rb.MovePosition(rb.position + move);
            }

            MoveInput = input;
        }
        private Vector2 GetLegacyInput()
        {
            float horizontal = 0f;
            float vertical = 0f;

            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) horizontal -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) horizontal += 1f;
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) vertical -= 1f;
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) vertical += 1f;

            return new Vector2(horizontal, vertical);
        }

        public void Roll()
        {
            if (currectTimeRoll > 0f) return;
            StartCoroutine(RollCoroutine());
        }

        private IEnumerator RollCoroutine()
        {
            currectTimeRoll = timeRoll;
            isRolling = true;

            yield return new WaitForSeconds(1f);
            isRolling = false;
        }
    }
}