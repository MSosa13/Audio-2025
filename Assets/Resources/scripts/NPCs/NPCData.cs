using System;
using UnityEngine;

public class NPCData
{

    [Serializable]
    public class NPC
    {
        public string name;
        public string[] story;
    }

    [Serializable]
    public class NPCList
    {
        public NPC[] npcs;
    }

    
}
