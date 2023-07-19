using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonEvents : MonoBehaviour
{
    [SerializeField] private Button[] _buttons;
    // Start is called before the first frame update
    void Awake()
    {
        _buttons[0].onClick.AddListener(OnStandModeClicked);
        _buttons[1].onClick.AddListener(OnQuickMatchClicked);
    }

    private void OnStandModeClicked()
    {
        SceneManager.LoadScene("StandModeScene");
    }

    private void OnQuickMatchClicked()
    {
        SceneManager.LoadScene("QuickMatchScene");
    }

}
