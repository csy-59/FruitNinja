using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SliceableFruit : SliceableObj
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] float randomAngle = 1f;
    [SerializeField] private Transform[] effectObjs;
    [SerializeField] private ParticleSystem[] effects;
    [SerializeField] private int score;
    private WaitForSeconds waitForEffectEnd;

    public UnityEvent OnFruitDetroy = new UnityEvent();
    public UnityEvent<int> OnFruitSliced = new UnityEvent<int>();

    [Header("Sound")]
    [SerializeField] private AudioSource audio;
    [SerializeField] private AudioClip sliced;

    private void Start()
    {
        Init();

        GameManager.Instance.OnGameEnd.AddListener(OnGameOver);
    }

    private void Init()
    {
        render.enabled = true;
        colli.enabled = true;

        float maxEffectTime = 0f;
        foreach(var effect in effects)
        {
            if(maxEffectTime < effect.time)
            {
                maxEffectTime = effect.time;
            }
        }

        float clipLength = sliced.length;
        waitForEffectEnd= new WaitForSeconds(Mathf.Max(maxEffectTime, clipLength));

        foreach(var obj in effectObjs)
        {
            obj.SetParent(transform);
            obj.gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        foreach (var obj in effectObjs)
        {
            obj.SetParent(transform);
            obj.gameObject.SetActive(false);
        }
    }

    public override void Sliced()
    {
        base.Sliced();

        foreach (var obj in effectObjs)
        {
            obj.SetParent(null);
            obj.position = transform.position;
            obj.rotation = transform.rotation;
            obj.gameObject.SetActive(true);
        }

        audio.PlayOneShot(sliced);

        OnFruitSliced?.Invoke(score);
        StartCoroutine(CoSliceEffect());
    }

    public void Shot()
    {
        Vector3 randomDirection = Vector3.up + new Vector3(
            Random.Range(-randomAngle, randomAngle),
            0,
            Random.Range(-randomAngle, randomAngle)
        );

        rb.AddForce(randomDirection * GameManager.Instance.ShotForce, ForceMode.Impulse);
        //rb.AddTorque(Vector3.right * 250f);
        rb.maxAngularVelocity = 500f;
    }

    public void OnGameOver()
    {
        Destroy(gameObject);
    }

    private IEnumerator CoSliceEffect()
    {
        yield return waitForEffectEnd;

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        OnFruitDetroy.Invoke();
        foreach (var obj in effectObjs)
        {
            Destroy(obj);
        }
    }
}
