using UnityEngine;

public abstract class UIScreenBase : MonoBehaviour
{
    [SerializeField] private ScreenName _screenName;

    public ScreenName GetScreenName()
    {
        return _screenName;
    }

    public void EnableScreen()
    {
        gameObject.SetActive(true);
        OnScreenLoaded();
    }

    public void DisableScreen()
    {
        gameObject.SetActive(false);
    }

    public abstract void SetData(params object[] data);

    public abstract void OnScreenLoaded();
}

public enum ScreenName
{
    homeScreen,
    gameplayScreen
}
