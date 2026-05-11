using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            anim.SetTrigger("Idle");
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            anim.SetTrigger("Run");
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            anim.SetTrigger("Jump");
        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            anim.SetTrigger("Hit");
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            anim.SetTrigger("Hurt");
        }
    }
}