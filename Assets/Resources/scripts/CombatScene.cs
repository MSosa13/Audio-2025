using System.Collections;
using UnityEngine;
using System.Collections.Generic;

public class CombatScene : MonoBehaviour
{
    [SerializeField] GameObject enemy;

    [SerializeField] GameObject e1;
    [SerializeField] GameObject e2;
    [SerializeField] GameObject e3;
    [SerializeField] GameObject e4;
    [SerializeField] GameObject e5;

    List<GameObject> enemies;

    bool fight = false;


    private void Start()
    {
        enemies = new List<GameObject>() {e1, e2, e3, e4, e5 };
    }
    private void Update()
    {
        if (DialogueManager.Instance.tw.combat && !fight)
        {
            fight = true;
            StartCoroutine(FightScene());
        }
    }

    void OnCombatTriggered()
    {
        enemy.SetActive(true);
        AudioManager.instance.Combat.TransitionTo(AudioManager.instance.transitionTime);

    }
    void ExitCombat()
    {
        AudioManager.instance.Exploration.TransitionTo(AudioManager.instance.transitionTime);
        
        foreach (GameObject enemy in enemies)
        {
            enemy.SetActive(true);
        }

        enemy.SetActive(false);
        AudioManager.instance.enemyKilled = 0;
        fight = false;
        DialogueManager.Instance.tw.combat = false;
    }

    IEnumerator FightScene()
    {
        yield return new WaitForSeconds(2);
        OnCombatTriggered();
        yield return new WaitUntil(() => AudioManager.instance.enemyKilled >= 5);
        ExitCombat();
    }
}
