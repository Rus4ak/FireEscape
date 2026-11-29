using UnityEngine;

public class MainMenu : MonoBehaviour
{
    private void Awake()
    {
        Y8Data.Instance.LoadData();
    }
}
