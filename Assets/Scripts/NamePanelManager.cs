using TMPro;
using UnityEngine;

public class NamePanelManager : MonoBehaviour
{
    [SerializeField] private TMP_InputField nameField;


    private void OnEnable()
    {
        nameField.onEndEdit.AddListener(CheckName);
    }

    private void OnDisable()
    {
        nameField.onEndEdit.RemoveListener(CheckName);
    }

    private void CheckName(string newName)
    {
        Debug.Log(newName);

        Debug.Log(nameField.text);
    }
}
