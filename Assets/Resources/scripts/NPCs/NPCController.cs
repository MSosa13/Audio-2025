using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class NPCController : MonoBehaviour
{
    private Vector2 position;

    [SerializeField] GameObject interactable;
    GameObject player;
    Canvas dialogue;
    [SerializeField] private string npcName;

    bool pop;
    private NPCData.NPC npcData;


    private void Start()
    {
        player = GameObject.FindWithTag("Player");
        dialogue = GameObject.FindWithTag("Dialogue").GetComponent<Canvas>();
        position = transform.position;
        npcData = NpcManager.instance.GetNPC(npcName);
    }

    void Update()
    {
        PopUp();

        if (interactable.activeSelf && Input.GetButtonDown("Interact"))
        {
            if (DialogueManager.Instance.isTalking) return;
            StartCoroutine(Talk());
        }

    }

    void PopUp()
    {
       if (pop) return;

       float dis = Vector2.Distance(player.transform.position, position);
       if (dis < 4f ) interactable.SetActive(true); else interactable.SetActive(false);
    }

    IEnumerator Talk()
    {
        pop = true;
        interactable.SetActive(false);

        DialogueManager.Instance.BeginTalk(npcData.name);

        yield return new WaitUntil(() => DialogueManager.Instance.isTalking == false);

        interactable.SetActive(true);

        yield return new WaitForSeconds(1);
        pop = false;
    }

}
