using System.Collections;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    private static UIManager _instance;

    public static UIManager Instance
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
    //bool isInteractable = false;
    public TMP_Text WordTextUI;
    public TMP_Text SpeakName;
    public GameObject Dialouge;

    public GameObject QuestPanel;
    public TMP_Text QuestName;
    public TMP_Text CurrentQuestStatus;
    public GameObject EndPanel;

    public QuestGenerator lastQuest = null;

    private void Awake()
    {
        // ตรวจสอบว่ามี Instance อยู่แล้วหรือไม่
        if (_instance == null)
        {
            // กำหนดให้ Instance นี้เป็น Singleton
            _instance = this;

            // ป้องกันไม่ให้ Object นี้ถูกทำลายเมื่อมีการโหลด Scene ใหม่
            DontDestroyOnLoadManager.AddDontDestroyOnLoad(gameObject);
            //DontDestroyOnLoad(gameObject);

            Debug.Log("GameManager Singleton Initialized.");
        }
        else
        {
            // ถ้ามี Instance อื่นอยู่แล้ว (มาจาก Scene ก่อนหน้า) ให้ทำลายตัวเองทิ้ง
            Debug.Log("Duplicate GameManager found. Destroying self.");
            Destroy(gameObject);
        }
    }

    /*public void SetDialogue(string context, string Name)
    {
        if (!isInteractable)
        {
            CancelInvoke("CloseWord");
        }
        isInteractable = false;
        WordTextUI.text = context;
        SpeakName.text = Name;
        Dialouge.SetActive(true);
        Invoke("CloseWord", 3);
    }*/

    public IEnumerator ShowDialogue(string[] lines, string name)
    {
        foreach (var text in lines)
        {
            WordTextUI.text = text;
            SpeakName.text = name;
            Dialouge.SetActive(true);
            yield return new WaitForSeconds(3);
        }
        Dialouge.SetActive(false);
        WordTextUI.text = "";
        SpeakName.text = "";
        if (QuestManager.Instance.GameFinish())
        {
            GameManager.Instance.scoreText.enabled = false;
            GameManager.Instance.HPBar.enabled = false;
            EndPanel.SetActive(true);
            GameManager.Instance.TogglePause();
            GameManager.Instance.pauseMenuUI.SetActive(false);
        }
    }

    /*void CloseWord()
    {
        //isInteractable = true;
        Dialouge.SetActive(false);
        WordTextUI.text = "";
        SpeakName.text = "";
    }*/

    public void SetUIQuest()
    {
        QuestGenerator quest = lastQuest;
        if (quest != null && !quest.completedQuest)
        {
            int loopCount = 0;
            string _namesToDo = "";
            foreach (var i in quest.NameToDo)
            {
                string finishOrNot = "";
                if (quest.whatThisQuest[loopCount] == 3) //enemyKill
                {
                    int currentKill = (GameManager.Instance.enemyKilled - quest.lastKillCount);
                    if (currentKill == quest.StatusCount[loopCount])
                    {
                        finishOrNot = " {FINISHED}";
                    }
                    _namesToDo += "Kill " + i + " " + (GameManager.Instance.enemyKilled - quest.lastKillCount) + "/" + quest.StatusCount[loopCount] + finishOrNot + "\n";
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
                        finishOrNot = " {FINISHED}";
                    }
                    _namesToDo += "Collect " + i + " " + itemCount + "/" + quest.StatusCount[loopCount] + finishOrNot + "\n";
                }
                else if (quest.whatThisQuest[loopCount] == 1) //reachDestination
                {
                    _namesToDo += "Go to " + i + finishOrNot + "\n";
                }
                loopCount++;
            }

            CurrentQuestStatus.text = _namesToDo;
            QuestName.text = quest.questName;
            QuestPanel.SetActive(true);
        }
        else
        {
            QuestPanel.SetActive(false);
        }
    }

    private void Update()
    {
        SetUIQuest();
    }
}
