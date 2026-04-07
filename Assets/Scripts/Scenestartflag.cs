using UnityEngine;

public class Scenestartflag : MonoBehaviour
{
    void Start()
    {
        LevelManager.Instance?.ResetSceneFlag();
    }
}
