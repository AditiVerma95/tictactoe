using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public event EventHandler<GridClickEventArgs> OnClickedGridPosition;

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.Log("More than one GameManager detected!");
        }
        Instance = this;
    }

    public class GridClickEventArgs : EventArgs
    {
        public int x;
        public int y;
    }

    public void ClickedGridPosition(int x, int y)
    {
        Debug.Log("Clicked: " + x + "," + y);

        OnClickedGridPosition?.Invoke(
            this,
            new GridClickEventArgs()
            {
                x = x,
                y = y
            }
        );
    }
}
