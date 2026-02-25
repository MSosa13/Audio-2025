using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.PlayerLoop;


public class ChangeDialogue : MonoBehaviour
{
    public bool questActive;
    public bool questDone;
    string[] lines;
    public string c_line;
    public NPCData.NPC c_NPC;


    public void ChangeText(string namedNPC)
    {

        c_NPC = NpcManager.instance.GetNPC(namedNPC);


        lines = new string[c_NPC.story.Length];
        
        for (int i = 0; i < c_NPC.story.Length; i++)
        {
            lines[i] = c_NPC.story[i];
        }

        if (DialogueManager.Instance.typewriter != null) StopCoroutine(DialogueManager.Instance.typewriter);
        DialogueManager.Instance.typewriter = StartCoroutine(DialogueManager.Instance.tw.TypewriterEffect(lines));


    }

}
