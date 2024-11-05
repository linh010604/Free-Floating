using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float playerSpeed = 3f;
    [SerializeField] private float jumpStrength = 3f;
    private Rigidbody rigid;
    [SerializeField] private bool isGrounded;

    private void Start()
    {
        rigid = GetComponent<Rigidbody>();
    }


    // Update is called once per frame
    void Update()
    {
        rigid.velocity = new Vector3(playerSpeed * Input.GetAxis("Horizontal"), rigid.velocity.y, rigid.velocity.z);
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded) Jump();

    }

    private void Jump()
    {
        rigid.velocity = new Vector3(rigid.velocity.x, jumpStrength, rigid.velocity.z);
        isGrounded = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") && collision.gameObject.transform.position.y < transform.position.y) isGrounded = true;
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground")) isGrounded = false;
    }
}
