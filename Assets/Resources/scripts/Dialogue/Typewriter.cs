using System.Collections;
using TMPro;
using UnityEngine.UI;
using UnityEngine;

public class Typewriter : MonoBehaviour
{
    [SerializeField] Image dialogueBox;
    [SerializeField] Image npcNameBox;
    [SerializeField] AudioSource szh;
    [SerializeField] AudioSource brb;
    public float textSpeed;
    public TextMeshProUGUI npcText;
    public TextMeshProUGUI npcName;

    public event System.Action OnDialogueFinished;
    public bool isTalking;
    public bool questActive;
    public bool isTyping;
    public string c_Text;
    public string c_Name;
    public int? c_QuestID;
    public NPCData.NPC c_NPC;

    public bool combat = false;

    public IEnumerator TypewriterEffect(string[] lines) //animación de escribir
    {


        dialogueBox.enabled = true;
        npcNameBox.enabled = true;
        npcName.text = c_Name;

        isTalking = true;

        foreach (string line in lines)
        {
            yield return new WaitForEndOfFrame();
            npcText.text = line;
            npcText.ForceMeshUpdate();
            c_Text = npcText.text;


            npcText.maxVisibleCharacters = 0;

            int messageLength = line.Length;

            isTyping = true;

            while (npcText.maxVisibleCharacters < messageLength)
            {
                npcText.maxVisibleCharacters++;
                yield return new WaitForSeconds(textSpeed);
            }

            isTyping = false;

            if (line == "Seize him!")
            {
                szh.Play();
                combat = true;
                Debug.Log("Combat triggered!");
            }
            if (line == "You must go see the mage, he is doing… something, past that bridge over there.") brb.Play();

            while (true)
            {
                if (Input.GetButtonDown("Interact")) break;
                yield return null;
            }

            DialogueManager.Instance.audioSource.Play();
            yield return new WaitForEndOfFrame();

            
        }

        isTalking = false;
        OnDialogueFinished?.Invoke();
    }

    public void FinishLine() //para que el player pueda skippear la animacion
    {
        npcText.text = c_Text;
        npcText.maxVisibleCharacters = int.MaxValue;
        isTyping = false;
    }
}
