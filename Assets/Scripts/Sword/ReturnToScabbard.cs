using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ReturnToScabbard : MonoBehaviour
{
    [SerializeField] private Transform scabbard;
    [SerializeField] private float returnTime = 0.5f;

    [SerializeField] private AnimationCurve curve =
        AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Return()
    {
        StopAllCoroutines();
        StartCoroutine(CoProcess());

        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    private IEnumerator CoProcess()
    {
        if (scabbard == null)
            yield break;

        float elapsedTime = 0f;
        transform.localRotation = Quaternion.Euler(Vector3.zero);

        while (true)
        {
            if (elapsedTime >= returnTime)
                break;

            float value = curve.Evaluate(elapsedTime / returnTime);
            transform.position = Vector3.Lerp(transform.position, scabbard.position, value);

            elapsedTime += Time.deltaTime;

            yield return null;
        }

        transform.position = scabbard.position;
    }
}
