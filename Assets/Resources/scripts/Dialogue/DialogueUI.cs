using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{

    [SerializeField] Image dialogueBox;
    [SerializeField] Image npcNameBox;
    public TextMeshProUGUI npcText;
    public TextMeshProUGUI npcName;


    private void Awake()
    {
        dialogueBox.enabled = false;
        npcNameBox.enabled = false;
    }

    public void StartDialogueUI()
    {

    }

    public void FinishDialogueUI()
    {
        npcText.text = "";
        npcName.text = "";
        dialogueBox.enabled = false;
        npcNameBox.enabled = false;

    }

}
