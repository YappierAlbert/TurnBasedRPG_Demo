using UnityEngine;

public class CutsceneDialogue : MonoBehaviour
{
    [SerializeField] private NPC npc;

    public void PlayDialogue()
    {
        npc.StartDialogue();
        npc.EndDialogue();
    }
}