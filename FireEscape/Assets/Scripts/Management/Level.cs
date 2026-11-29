using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Level : MonoBehaviour
{
    [SerializeField] private int _level;
    [SerializeField] private LevelsMenu _levelsMenu;
    [SerializeField] private int _successToOpen;
    [SerializeField] private Button _selectButton;
    [SerializeField] private TMP_Text _selectText;

    private void Start()
    {
        CheckSelected();
    }

    private void CheckUnlock()
    {
        if (_levelsMenu.SuccessRate >= _successToOpen)
        {
            _selectButton.interactable = true;
            _selectText.text = "SELECT";
        }
        else
        {
            _selectButton.interactable = false;
            _selectText.text = $"{_levelsMenu.SuccessRate} / {_successToOpen}";
        }
    }

    private void CheckSelected()
    {
        if (_level == (int)GameData.selectedLevel)
        {
            _selectButton.interactable = false;
            _selectText.text = "SELECTED";
        }
        else
        {
            CheckUnlock();
        }
    }

    private void OnEnable()
    {
        _levelsMenu.OnSelectLevel += CheckSelected;
    }

    private void OnDisable()
    {
        _levelsMenu.OnSelectLevel -= CheckSelected;
    }
}
