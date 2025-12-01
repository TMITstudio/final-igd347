using UnityEngine;

public class CollectItemQuest : MonoBehaviour
{
    [SerializeField] private string title;
    [SerializeField] private string description;
    [SerializeField] private string itemName;
    [SerializeField] private int targetItemCollect;

    public string Title { get => title; set => title = value; }
    public string Description { get => description; set => description = value; }
    public bool IsCompleted { get; set; }
    public bool IsAvailable { get; set; }
    public string ItemName => itemName;
    public int TargetItemCollect => targetItemCollect;

    Player plr = FindAnyObjectByType<Player>();
    /*public bool CompleteQuest()
    {
        int itemCount = 0;
        plr.inventory.ForEach(item =>
        {
            if (item.Name == itemName)
            {
                itemCount += item.GetComponent<CollectableItem>().value;
            }
        });
        if (itemCount >= targetItemCollect && !IsCompleted)
        {
            IsCompleted = true;
            //QuestManager.Instance.CompleteQuest(this);
            plr.inventory.ForEach(item =>
            {
                if (item.Name == itemName)
                {
                    CollectableItem itemCollect = item.GetComponent<CollectableItem>();
                    int valueItem = itemCollect.value;
                    if (valueItem - itemCount > 0)
                    {
                        itemCollect.value = valueItem - itemCount;
                    }
                    else
                    {
                        itemCount -= valueItem;
                        Destroy(item);
                    }
                }
            });
            return true;
        }
        return false;
    }*/

    /*public bool StartQuest()
    {
        if (IsAvailable)
        {
            IsAvailable = false;
            //QuestManager.Instance.AddQuest(this);
            return true;
        }
        return false;
    }*/

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        IsCompleted = false;
        IsAvailable = true;
    }
}
