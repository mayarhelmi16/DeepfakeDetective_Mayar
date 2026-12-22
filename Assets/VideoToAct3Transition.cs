using UnityEngine;
using UnityEngine.SceneManagement;

public class VideoToAct3Transition : MonoBehaviour
{
    public string act3SceneName = "Act3Proof";

    public void LoadAct3Scene()
    {
        SceneManager.LoadScene(act3SceneName);
    }
}