using UnityEngine;

public class NpcManager : MonoBehaviour
{
    public static NpcManager instance;
    public NPCData.NPC[] npcs;


    private void OnEnable()
    {
        if (instance == null) instance = this; else Destroy(gameObject);
    }
    private void Awake()
    {
        TextAsset npcData = Resources.Load<TextAsset>("JSON/NPCs");
        if (npcData != null)
        {
            NPCData.NPCList npcList = JsonUtility.FromJson<NPCData.NPCList>(npcData.text);
            npcs = npcList.npcs;
        }
    }
    public NPCData.NPC GetNPC(string name)
    {
        foreach (var npc in npcs)
        {
            if (npc.name == name)
                return npc;
        }
        return null;
    }

}
