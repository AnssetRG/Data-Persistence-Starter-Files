using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance { get; private set; }

    [SerializeField] private Animator fadeAnimator;

    IEnumerator AnimationTransition;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }else
        {
            Instance = this;

            DontDestroyOnLoad(gameObject);
        }
    }

    public void LoadScene(string sceneName)
    {
        AnimationTransition = TransitionAnimation(sceneName);

        StartCoroutine(AnimationTransition);
    }

    public void ExitGame()
    {
        StartCoroutine(TransitionExit());
    }

    private IEnumerator TransitionAnimation(string sceneName)
    {
        fadeAnimator.SetTrigger("Fade In");

        yield return new WaitForSeconds(1.0f);

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);

        while (!asyncLoad.isDone)
        {
            // Update loading bar here if needed: float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
            yield return null; // Wait for the next frame
        }

        fadeAnimator.SetTrigger("Fade Out");
    }

    private IEnumerator TransitionExit()
    {
        fadeAnimator.SetTrigger("Fade In");

        yield return new WaitForSeconds(1.0f);

#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit(); // original code to quit Unity player
#endif
    }
}
