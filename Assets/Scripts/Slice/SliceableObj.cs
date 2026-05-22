using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SocialPlatforms.Impl;

public class SliceableObj : MonoBehaviour
{
    [SerializeField] protected Collider colli;
    [SerializeField] protected MeshRenderer render;

    public virtual void Sliced()
    {
        render.enabled = false;
        colli.enabled = false;
    }
}
