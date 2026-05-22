using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SliceableBox : SliceableObj
{
    public UnityEvent OnSliced = new UnityEvent();

    private void OnEnable()
    {
        render.enabled = true;
        colli.enabled = true;
    }

    public override void Sliced()
    {
        base.Sliced();

        OnSliced?.Invoke();
    }
}
