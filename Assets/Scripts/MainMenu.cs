using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private DataHolder dataSaved;

    [SerializeField] private Button selectButton;
    [SerializeField] private Button playButton;
    [SerializeField] private Button exitButton;

    [SerializeField] private HighScorePanel highScorePanel;
    [SerializeField] private ScorePanel scorePanel;
    [SerializeField] private NamePanelManager namePanelManager;

    private void Awake()
    {
        dataSaved.SetUp();
    }

    private void Start()
    {
        highScorePanel.SetPanel(dataSaved);

        namePanelManager.InitializeName();
    }

    private void OnEnable()
    {
        dataSaved.OnPlayerNameLoaded += UpdateScorePanel;
        playButton.onClick.AddListener(LoadGame);
        exitButton.onClick.AddListener(ExitGame);
    }

    private void OnDisable()
    {
        dataSaved.OnPlayerNameLoaded -= UpdateScorePanel;
        playButton.onClick.RemoveListener(LoadGame);
        exitButton.onClick.RemoveListener(ExitGame);
    }

    private void UpdateScorePanel()
    {
        scorePanel.SetPanel(dataSaved);
    }

    private void LoadGame()
    {
        SceneTransitionManager.Instance.LoadScene("main");
    }

    private void ExitGame()
    {
        SceneTransitionManager.Instance.ExitGame();
    }
}