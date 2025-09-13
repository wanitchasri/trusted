using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    [Header("Controller")]
    [SerializeField] Animator animator;
    public bool trig;
    private float directionDampTime = 0.25f;

    [Header("Camera Settings")]
    Vector3 cameraOffset = Vector3.zero;                            
    [SerializeField] private float distance = -0.1f;                 
    [SerializeField] private float height = 1.7f;
    [SerializeField] private Vector3 centerOffset = new Vector3(0, 3f, 0);  
    [SerializeField] private float smoothSpeed = 5f;

    [Header("Camera Info")]
    Transform cameraTransform;
    public Transform playerTransform;
    public Transform Plane;

    public int counter = 0;
    public bool enable = true;
    Vector3 lastPosition;

    public bool attacked;
    public bool usedAbility;
    IEnumerator stuntcrt;


    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        OnStartFollowing();
    }

    private void Update()
    {
        HandlePlayerControl();

        bool clickedAttack = Input.GetMouseButtonDown(0);
		bool clickedAbility = Input.GetMouseButtonDown(2);

        if (clickedAttack && !attacked)
        {
            attacked = true;
            Stunt();
        }
        if (clickedAbility && !usedAbility)
        {
            usedAbility = true;
            Heal();
        }
             
    }

    void Stunt()
    {
        animator.SetBool("GotHit", true);
        StartCoroutine(StuntEffect());
    }

    void Heal()
    {
        animator.SetBool("GotHit", false);
    }

    IEnumerator StuntEffect()
    {
        yield return new WaitForSeconds(5f);
        animator.SetBool("GotHit", false);
    }

    void HandlePlayerControl()
    {
        // deal with Jumping
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

        // only allow jumping if we are running.
        if (stateInfo.IsName("Base Layer.Run"))
        {
            //// When using trigger parameter
            //         if (Input.GetButtonDown("Fire2")) animator.SetTrigger("Jump"); 
        }

        if (!enable)
        {
            transform.position = lastPosition;
        }

        // deal with movement
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        // prevent negative Speed.
        if (v < 0)
        {
            v = 0;
        }
        
        // set the Animator Parameters
        animator.SetFloat("Direction", h, directionDampTime, Time.deltaTime);
        animator.SetFloat("Speed", h * h + v * v);

    }

    // Update is called once per frame
    void LateUpdate()
    {
        // animator.SetBool("Look Around", trig);
        Follow();
    }

    public void OnStartFollowing()
    {
        cameraTransform = Camera.main.transform;
    }
    void Follow()
    {
        cameraOffset.z = -distance;
        cameraOffset.y = height;

        cameraTransform.position = Vector3.Lerp(cameraTransform.position, playerTransform.position + playerTransform.TransformVector(cameraOffset), smoothSpeed * Time.deltaTime);
        cameraTransform.LookAt(playerTransform.position + centerOffset);
    }

    private void OnTriggerExit(Collider other)
    {
        enable = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag == "Weapon")
        {
            enable = true;
            counter = 1;
            lastPosition = transform.position;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.transform.tag == "Weapon")
        {
            counter = 1;
            enable = true;
            lastPosition = transform.position;
        }
        else
        {
            if (other.transform.tag == "Player") { }
            else { enable = false; }

            //if (counter == 1)
            //{
            //    enable = true;
            //}
        }
    }
}
