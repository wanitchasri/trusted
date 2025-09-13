using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestAnimator : MonoBehaviour
{
	[SerializeField] Animator animator;
	private float directionDampTime = 0.25f;

	// Start is called before the first frame update
	void Start()
    {
		animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
		AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

		// deal with movement
		float h = Input.GetAxis("Horizontal");
		float v = Input.GetAxis("Vertical");

		// prevent negative Speed.
		if (v < 0)
		{
			v = 0;
		}

		// set the Animator Parameters
		animator.SetFloat("Speed", h * h + v * v);
		animator.SetFloat("Direction", h, directionDampTime, Time.deltaTime);
	}
}
