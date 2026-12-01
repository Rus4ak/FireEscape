using System;
using TMPro;
using UnityEngine;

public class LevelsMenu : MonoBehaviour
{
    [SerializeField] private TMP_Text _successRateText;
    [SerializeField] private GameObject _successRateHint;

    public int SuccessRate { get; private set; }
    public event Action OnSelectLevel;

    private void Awake()
    {
        SuccessRate = (int)(GameData.rescuedPeople - GameData.lostPeople);

        _successRateText.text = $"Success rate: {SuccessRate}";

        if (HintData.isShowSuccessRateHint)
            _successRateHint.SetActive(true);
    }

    public void SelectLevel(float level)
    {
        GameData.selectedLevel = level;
        Y8Data.Instance.SaveLevel();

        OnSelectLevel?.Invoke();
    }

    public void CloseHint()
    {
        _successRateHint.SetActive(false);
        HintData.isShowSuccessRateHint = false;
        Y8Data.Instance.SaveHint();
    }
}
