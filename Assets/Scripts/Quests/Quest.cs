using UnityEngine;

public abstract class Quest : MonoBehaviour{
    private static int generatedId = 0;
    [Header("Quest Data")]
    [SerializeField] protected int _id;
    [SerializeField] protected string _name;
    [SerializeField] protected string _description;
    [SerializeField] protected bool _questCompleted = false;
    
    public int Id { get => _id; }
    public bool IsQuestCompleted { get => _questCompleted; set => _questCompleted = value; }
    public string QuestName { get => _name; }
    public string Description { get => _description; }

    private void Awake () => _id = ++generatedId;
}
