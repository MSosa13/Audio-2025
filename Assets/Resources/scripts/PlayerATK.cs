using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerATK : MonoBehaviour
{
    [SerializeField] int playerDMG = 3;
    [SerializeField] GameObject AttackHB;
    [SerializeField] float atkCD;
    [SerializeField] float atkReload = 5;

    bool canAttack;
    
    Animator anim;
    AudioSource auds;

    private void Start()
    {
        anim = GetComponent<Animator>();
        auds = GetComponent<AudioSource>();
        AttackHB.SetActive(false);

    }

    private void Update()
    {
        Attack();
        Cooldown();
    }

    void Attack()
    {
        if (Input.GetButtonDown("Fire1") && canAttack)
        {
            anim.SetTrigger("ATK");
            atkCD = atkReload;
            
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyBehaviour enemy = other.GetComponent<EnemyBehaviour>();
            enemy.Hit();
            enemy.hp -= playerDMG;
        }
    }

    void Cooldown()
    {

        if (atkCD <= 0)
        {
            atkCD = 0;
            canAttack = true;
        }
        else canAttack = false;

        if (!canAttack)
        {
            atkCD -= Time.deltaTime;
        }
        
    }

    void EnableHitbox()
    {
        AttackHB.SetActive(true);

    }
    void DisableHitbox()
    {
        AttackHB.SetActive(false);
    }
    void SwordFX()
    {
        auds.Play();
    }
}
