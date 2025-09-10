using UnityEngine;

public class PlayerControls : MonoBehaviour
{
    public float moveSpeed = 3f;
    public Animator animator;

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        transform.Translate(horizontal * moveSpeed * Time.deltaTime, 0, 0);
        transform.Translate(0, vertical * moveSpeed * Time.deltaTime, 0);

        animator.SetFloat("vertical", vertical);
        animator.SetFloat("horizontal", horizontal);

    }



}
