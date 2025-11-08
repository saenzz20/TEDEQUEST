using System.Collections;
using UnityEngine;


[RequireComponent(typeof(Collider))]
public class AnimalController : MonoBehaviour
{
    [Header("Metadata")]
    public string speciesName = "Unknown"; // asigna desde prefab o inspector
    [HideInInspector] public bool isTarget = false;


    [Header("Movement")]
    public bool isMoving = false;
    public float moveSpeed = 0.5f;


    private Animator animator;
    private bool interactive = true;
    private Vector3 moveDir;


    private void Awake()
    {
        animator = GetComponent<Animator>();
        // asegurar collider
        var col = GetComponent<Collider>();
        if (col == null) gameObject.AddComponent<BoxCollider>();
        if (col != null) col.isTrigger = false;
    }


    public void Initialize(string species, bool target, bool moving, float speed)
    {
        speciesName = species;
        isTarget = target;
        isMoving = moving;
        moveSpeed = speed;


        if (animator != null)
        {
            animator.SetFloat("Speed", moveSpeed);
        }


        if (isMoving)
        {
            // definir direccion inicial
            moveDir = Quaternion.Euler(0, Random.Range(0, 360), 0) * Vector3.forward;
        }
    }


    private void Update()
    {
        if (!isMoving) return;
        transform.position += moveDir * (moveSpeed * Time.deltaTime);


        // cambio de direccion ocasional
        if (Random.value < 0.01f) moveDir = Quaternion.Euler(0, Random.Range(-90f, 90f), 0) * moveDir;
    }


    public void OnSelected()
    {
        if (!interactive) return;
        interactive = false;


        float t = Time.time - GameManager.Instance.trialStartTime;
        GameManager.Instance.ReportSelection(this, t);

        // feedback visual: desactivar o reproducir anim
        StartCoroutine(PlaySelectionFeedback());
    }


    IEnumerator PlaySelectionFeedback()
    {
        // animacion de desaparecer o particula: simple desactivar renderer luego de 0.3s
        yield return new WaitForSeconds(0.25f);
        var rends = GetComponentsInChildren<Renderer>();
        foreach (var r in rends) r.enabled = false;
        // opcional: Destroy(gameObject, 2f);
    }


    public void DisableInteraction()
    {
        interactive = false;
    }
}