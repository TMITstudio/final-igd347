using UnityEngine;

public class QuestGenerator
{
    public string questName;
    public string questDescription;
    public int[] whatThisQuest;
    public int[] StatusCount;
    public string[] NameToDo;
    public bool completedQuest = false;
    public int lastKillCount = 0;

    public QuestGenerator(string _questName, string _questDescription, int[] _whatThisQuest, int[] _StatusCount, string[] _NameToDo)
    {
        this.questName = _questName;
        this.questDescription = _questDescription;
        this.whatThisQuest = _whatThisQuest;
        this.StatusCount = _StatusCount;
        this.NameToDo = _NameToDo;
        foreach (int i in _whatThisQuest)
        {
            if (i == 3)
            {
                lastKillCount = GameManager.Instance.enemyKilled;
                break;
            }
        }
    }
}
