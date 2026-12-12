using UnityEngine;
public abstract class Item : MonoBehaviour {
    [Header("Item Settings")]
    private static int generatedId = 0;
    [SerializeField] protected string _name;
    [SerializeField] protected string _description;
    [SerializeField] protected Sprite _displayImage;

    [Header("Debug")]
    [SerializeField] protected int _id;
    public int Id               { get => _id; private set => _id = value; }
    public string Name          { get => _name; private set => _name = value; }
    public string Description   { get => _description; private set => _description = value; }
    public Sprite DisplayImage  { get => _displayImage;  private set => _displayImage = value; } 
    
    private void Awake () => _id = ++generatedId;
}
