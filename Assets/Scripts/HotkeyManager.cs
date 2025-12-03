using UnityEngine;

public class HotkeyManager : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.F7))
            Grid.instance.isGrid = !Grid.instance.isGrid;
    }
}
