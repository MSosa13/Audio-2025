using UnityEngine;

public class EnemyBehaviour : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] float mvSpeed;
    Rigidbody rb;
    Animator anim;
    public int hp = 5;
    public int enemyQ;

    AudioSource aus;
    private void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        aus = GetComponent<AudioSource>();
    }

    private void Update()
    {

        anim.SetFloat("Speed", rb.linearVelocity.magnitude);
        if (hp  <= 0)
        {
            Hit();
            enemyQ++;
            AudioManager.instance.enemyKilled++;
            gameObject.SetActive(false);
            hp = 5;
        }

    }

    public void Hit()
    {
        aus.Play();
    }

    private void FixedUpdate()
    {
        Vector3 dir = (player.transform.position - transform.position).normalized;
        transform.rotation = Quaternion.LookRotation(dir);
        rb.linearVelocity = dir * mvSpeed;

        if (Vector3.Distance(transform.position, player.transform.position) < 5f) rb.linearVelocity = Vector3.zero;

    }
}
