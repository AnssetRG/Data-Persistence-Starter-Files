using TMPro;
using UnityEngine;

public class NamePanelManager : MonoBehaviour
{
    [SerializeField] private DataHolder dataSaved;
    [SerializeField] private TMP_InputField nameField;

    private void OnEnable()
    {
        nameField.onEndEdit.AddListener(CheckName);
    }

    private void OnDisable()
    {
        nameField.onEndEdit.RemoveListener(CheckName);
    }

    public void InitializeName()
    {
        if (dataSaved.CurrentName == "") return;

        nameField.text = dataSaved.CurrentName;

        dataSaved.SetUp(dataSaved.CurrentName);
    }

    private void CheckName(string newName)
    {
        dataSaved.SetUp(newName);
    }
}
