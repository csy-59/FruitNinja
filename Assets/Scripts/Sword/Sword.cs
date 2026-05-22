using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;

public class Sword : MonoBehaviour
{

    [SerializeField] private Material capMaterail;
    [SerializeField] private Transform swordPoint;
    private Vector3 startPoint = Vector3.zero;

    private Rigidbody rb;

    private GameObject targetObj;
    private SliceableObj targetScript;

    public UnityEvent OnGrabEvent;
    public UnityEvent OnGrabExitEvent;

    [Header("Sound")]
    [SerializeField] private AudioSource audio;
    [SerializeField] private AudioClip equip;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<SliceableObj>(out targetScript) == false)
        {
            if (other.transform.parent.TryGetComponent<SliceableObj>(out targetScript) == false)
                return;
        }

        targetObj = other.gameObject;
        startPoint = swordPoint.position - transform.position;
    }

    private void Update()
    {
        Debug.DrawRay(transform.position, swordPoint.position - transform.position);
    }

    private void OnTriggerExit(Collider other)
    {
        if (targetObj == null)
            return;


        Vector3 endPoint = swordPoint.position - transform.position;
        Vector3 resultNoramlVector = Vector3.Cross(startPoint, endPoint);

        if ((startPoint - endPoint).magnitude < 0.1f)
            return;

        var objs = MeshSlicer.Instance.Slice(targetObj, targetObj.transform.position, resultNoramlVector, capMaterail);

        float dir = 1;
        foreach (var obj in objs)
        {
            Rigidbody rb = obj.AddComponent<Rigidbody>();
            rb.AddForce(Vector3.one * dir, ForceMode.Impulse);
            dir *= -1f;

            Destroy(obj, 0.5f);
        }

        targetScript.Sliced();
        targetObj = null;
        targetScript = null;
    }

    public void OnGrab(SelectEnterEventArgs args)
    {
        audio.PlayOneShot(equip);

        rb.isKinematic = false;
        transform.localRotation = Quaternion.Euler(Vector3.zero);
        OnGrabEvent?.Invoke();
    }

    public void Release(SelectExitEventArgs args)
    {
        OnGrabExitEvent?.Invoke();
    }
}
