using TMPro;
using UnityEngine;

public class NpcTalk : NPC, IInteractable
{
    public bool canTalk = true;
    public bool isInteractable { get => canTalk; set => canTalk = value; }
    public TMP_Text interactionTextUI;
    public TMP_Text WordTextUI;
    public TMP_Text SpeakName;
    public GameObject panel;

    public string Context;
    public void Interact(Player player)
    {
        WordTextUI.text = Context;
        SpeakName.text = gameObject.name;
        panel.SetActive(true);
        Invoke("CloseWord", 3);
    }

    public override void SetUP()
    {
        interactionTextUI = GetComponentInChildren<TMP_Text>();
    }
    public void Update()
    {
        if (GetDistanPlayer() >= 2f || !canTalk)
        {
            interactionTextUI.gameObject.SetActive(false);
        }
        else
        {
            interactionTextUI.gameObject.SetActive(true);
        }
        Turn(player.transform.position - transform.position);
    }
    void CloseWord()
    {
        panel.SetActive(false);
        WordTextUI.text = "";
        SpeakName.text = "";
    }
}
