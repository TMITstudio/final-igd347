using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NpcTalkQuest : NPC, IInteractable
{
    public bool canTalk = true;
    public bool isInteractable { get => canTalk; set => canTalk = value; }
    public TMP_Text interactionTextUI;

    public string QuestName;
    public string questDescription;
    public int[] whatThisQuest;
    public string[] NameToDo;
    public int[] StatusCount;
    public int lastKillCount = 0;

    public string[] Context;
    public string[] ContextUnFinish;
    public string[] ContextFinish;
    public string[] ContextEnd;
    bool alreadyStartQuest = false;
    bool IsCompleteQuest = false;
    bool isEndContext = false;
    //QuestGenerator thisQuest;

    void Start()
    {
        QuestGenerator thisQuest = QuestManager.Instance.GetActiveQuestByName(QuestName);
        if (thisQuest != null)
        {
            lastKillCount = thisQuest.lastKillCount;
            alreadyStartQuest = true;
            if (thisQuest.completedQuest)
            {
                IsCompleteQuest = true;
                isEndContext = true;
            }
        }
    }

    void Update()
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

    public void Interact(Player player)
    {
        if (canTalk)
        {
            //IQuest quest = GetComponent<IQuest>();

            //UIManager _UIManager = UIManager.Instance;
            if (!alreadyStartQuest)
            {
                /*foreach (string text in Context)
                {
                    //UIManager.Instance.SetDialogue(text, Name);
                    isDialogueRunning = true;
                    
                    isDialogueRunning = false;
                }*/
                StartCoroutine(UIManager.Instance.ShowDialogue(Context, Name));
                QuestManager.Instance.AddQuest(QuestName, questDescription, whatThisQuest, StatusCount, NameToDo);
                alreadyStartQuest = true;
            }
            else
            {
                QuestGenerator quest = QuestManager.Instance.GetActiveQuestByName(QuestName);
                if (quest != null)
                {
                    if (!quest.completedQuest)
                    {
                        if (QuestManager.Instance.checkQuestFinish(QuestName))
                        {
                            quest.completedQuest = true;
                            IsCompleteQuest = true;
                        }
                    }
                }

                if (isEndContext)
                {
                    StartCoroutine(UIManager.Instance.ShowDialogue(ContextEnd, Name));
                    /*foreach (string text in ContextEnd)
                    {
                        UIManager.Instance.SetDialogue(text, Name);
                    }*/
                    //_UIManager.SetDialogue("Well.. Goodluck Sir!", Name);
                }
                else
                {
                    if (IsCompleteQuest)
                    {
                        /*int index = 0;

                        foreach (var i in whatThisQuest)
                        {
                            if (i == 2)
                            {
                                int itemCount = 0;
                                GameManager.Instance.inventory.ForEach(item =>
                                {
                                    if (item.Name == NameToDo[i])
                                    {
                                        //ItemGenerator itemCollect = item.GetComponent<ItemGenerator>();
                                        int valueItem = item.value;
                                        if (valueItem - itemCount > 0)
                                        {
                                            item.value = valueItem - itemCount;
                                        }
                                        else
                                        {
                                            itemCount -= valueItem;

                                            GameManager.Instance.inventory.Remove(item);
                                            //Destroy(item);
                                        }
                                    }
                                });

                                GameManager.Instance.inventory.Remove(GameManager.Instance.inventory.FindAll(i => i.Name == "dfsd"));
                            }
                            index++;
                        }*/

                        StartCoroutine(UIManager.Instance.ShowDialogue(ContextFinish, Name));
                        /*foreach (string text in ContextFinish)
                        {
                            UIManager.Instance.SetDialogue(text, Name);
                        }*/

                        isEndContext = true;
                        //_UIManager.SetDialogue("Thank you for helping me!", Name);
                    }
                    else
                    {
                        StartCoroutine(UIManager.Instance.ShowDialogue(ContextUnFinish, Name));

                        /*foreach (string text in ContextUnFinish)
                        {
                            UIManager.Instance.SetDialogue(text, Name);
                        }*/
                        //_UIManager.SetDialogue("You didn't finish the quest yet!", Name);
                    }
                }
            }
        }
    }

    public override void SetUP()
    {
        interactionTextUI = GetComponentInChildren<TMP_Text>();
    }

    /*int CheckHowManyItem(int i)
    {
        int itemCount = 0;
        GameManager.Instance.inventory.ForEach(item =>
        {
            if (item.Name == NameToDo[i])
            {
                ItemGenerator itemCollect = item;
                itemCount += itemCollect.value;
            }
        });
        return itemCount;
    }*/
}
