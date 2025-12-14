using UnityEngine;

public class GridPosition : MonoBehaviour
{
    [SerializeField] private int x;
    [SerializeField] private int y;


    public void OnMouseDown()
    {
        Debug.Log("meow" + x + "," + y);
        GameManager.Instance.ClickedGridPosition(x,y);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
