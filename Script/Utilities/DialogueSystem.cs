using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogueSystem : MonoBehaviour
{
    public GameObject dialogueCanvas;
    public float typeInterval = 0.08f;
    public string content;
    public Text textUI;

    private Coroutine typeCoroutineRef;
    // Start is called before the first frame update
    void Start()
    {
        dialogueCanvas.SetActive(false);
    }

    public void StartDialogue(string content)
    {
        this.content = content;
        this.dialogueCanvas.SetActive(true);
        typeCoroutineRef = StartCoroutine(TypeLine());
    }
    public void EndDialogue()
    {
        textUI.text = "";
        if (typeCoroutineRef != null)
        {
            StopCoroutine(typeCoroutineRef);
        }
        this.dialogueCanvas.SetActive(false);
    }
    IEnumerator TypeLine()
    {
        textUI.text = "";
        foreach (char character in content.ToCharArray())
        {
            textUI.text += character;
            yield return new WaitForSeconds(typeInterval);
        }
    }
}
