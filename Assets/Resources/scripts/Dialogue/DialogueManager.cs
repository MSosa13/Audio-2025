using UnityEngine;

public class DialogueManager : MonoBehaviour
{

    public Typewriter tw;
    public Coroutine typewriter;

    public string nameC;
    public bool isTalking;
    public int q;
    public ChangeDialogue cD;
    public DialogueUI dUI;
    public AudioSource audioSource;
    public static DialogueManager Instance;

    public bool bowpuzzle;

    private void Awake()
    {
        if (Instance == null) Instance = this; else Destroy(gameObject);

        isTalking = false;
        tw.OnDialogueFinished += HandleDialogueFinished;

        tw.npcText.text = "";
        tw.npcName.text = "";

        DontDestroyOnLoad(gameObject);

    }

    public void BeginTalk(string name)
    {

        NPCData.NPC npc = NpcManager.instance.GetNPC(name);

        if (!isTalking) dUI.StartDialogueUI();
        tw.c_Name = name;
        isTalking = true;
        nameC = name;

        cD.ChangeText(name);

    }

    void HandleDialogueFinished()
    {
        dUI.FinishDialogueUI();
        isTalking = false;
    }

    private void Update()
    {
        if (tw.isTyping && Input.GetButtonDown("Interact"))
        {
            tw.FinishLine();
        }
    }

}
