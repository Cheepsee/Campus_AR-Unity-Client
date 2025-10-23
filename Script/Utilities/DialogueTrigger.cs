using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    public DialogueSystem ds;
    public string content;

    void OnTriggerEnter(Collider coll)
    {
        ds.StartDialogue(this.content);
    }

    void OnTriggerExit(Collider coll)
    {
        ds.EndDialogue();
    }

}
