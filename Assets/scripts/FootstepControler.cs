using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
public class FootstepController : MonoBehaviour
{
    [Header("FMOD")]
    [SerializeField] private EventReference footstepEvent;

    [Header("Timing")]
    [SerializeField] private float minStepInterval = 0.5f;
    [SerializeField] private float maxStepInterval = 0.6f;

    [Header("Movement")]
    [SerializeField] private float movementThreshold = 0.1f;

    private Rigidbody rb;
    private Coroutine footstepRoutine;

    // FMOD Ground Types
    private string currentGroundType = "A";

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        Vector3 horizontalVelocity = new Vector3(
            rb.linearVelocity.x,
            0f,
            rb.linearVelocity.z
        );

        bool isMoving = horizontalVelocity.magnitude > movementThreshold;

        if (isMoving && footstepRoutine == null)
        {
            footstepRoutine = StartCoroutine(PlayFootsteps());
        }
        else if (!isMoving && footstepRoutine != null)
        {
            StopCoroutine(footstepRoutine);
            footstepRoutine = null;
        }
    }

    private IEnumerator PlayFootsteps()
    {
        while (true)
        {
            PlayFootstep();

            yield return new WaitForSeconds(
                Random.Range(minStepInterval, maxStepInterval)
            );
        }
    }

    private void PlayFootstep()
    {
        EventInstance instance = RuntimeManager.CreateInstance(footstepEvent);

        instance.setParameterByNameWithLabel(
            "Ground Types",
            currentGroundType
        );

        instance.start();
        instance.release();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Pathway Param"))
        {
            currentGroundType = "B";
        }
        else if (other.CompareTag("Field Param"))
        {
            currentGroundType = "C";
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Pathway Param") ||
            other.CompareTag("Field Param"))
        {
            currentGroundType = "A";
        }
    }
}