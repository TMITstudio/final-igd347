using NUnit.Framework;
using NUnit.Framework.Interfaces;
using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    private static QuestManager _instance;

    public static QuestManager Instance
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("QuestManager instance is null! Is it in the scene?");
            }
            return _instance;
        }
    }

    private List<QuestGenerator> activeQuests = new List<QuestGenerator>();

    public void AddQuest(string _questName, string _questDescription, int[] _whatThisQuest, int[] _StatusCount, string[] _NameToDo)
    {
        activeQuests.ForEach(item =>
        {
            if (item.questName == _questName)
            {
                return;
            }
        });
        QuestGenerator quest = new QuestGenerator(_questName, _questDescription, _whatThisQuest, _StatusCount, _NameToDo);
        activeQuests.Add(quest);
        UIManager.Instance.lastQuest = quest;
    }

    public void CompleteQuest(string _questName)
    {
        activeQuests.ForEach(item =>
        {
            if (item.questName == _questName)
            {
                item.completedQuest = true;
                //activeQuests.Remove(item);
                return;
            }
        });
    }

    public QuestGenerator GetActiveQuestByName(string _questName)
    {
        return activeQuests.Find(item => item.questName == _questName);
    }

    public QuestGenerator GetFirstActiveQuest()
    {
        if (activeQuests.Count > 0)
        {
            return activeQuests[0];
        }
        else return null;
    }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoadManager.AddDontDestroyOnLoad(gameObject);
            //DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool checkQuestFinish(string _questName)
    {
        QuestGenerator quest = GetActiveQuestByName(_questName);
        if (quest != null)
        {
            int questFinish = 0;
            int loopCount = 0;
            foreach (var i in quest.NameToDo)
            {
                if (quest.whatThisQuest[loopCount] == 3) //enemyKill
                {
                    int currentKill = (GameManager.Instance.enemyKilled - quest.lastKillCount);
                    if (currentKill == quest.StatusCount[loopCount])
                    {
                        questFinish++;
                    }
                }
                else if (quest.whatThisQuest[loopCount] == 2) //collectItem
                {
                    int itemCount = 0;
                    GameManager.Instance.inventory.ForEach(item =>
                    {
                        if (item.Name == i)
                        {
                            itemCount += item.value;
                        }
                    });
                    if (itemCount >= quest.StatusCount[loopCount])
                    {
                        questFinish++;
                    }
                }
                else if (quest.whatThisQuest[loopCount] == 1) //reachDestination
                {
                    questFinish++;
                }
                loopCount++;
            }
            if (questFinish == quest.whatThisQuest.Length)
            {
                return true;
            }
        }
        return false;
    }

    public bool GameFinish()
    {
        List<QuestGenerator> quest = activeQuests.FindAll(i => i.completedQuest == true);
        if (quest.Count == 2)
        {
            return true;
        }
        return false;
    }
}
