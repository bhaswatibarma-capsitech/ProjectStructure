using System.Collections.Generic;
using UnityEngine;

public class UIHandler : MonoBehaviour
{

    [SerializeField] private List<UIScreenBase> screenList;
    private UIScreenBase lastLoadedScreen;
    public static UIHandler instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        ResetAllScreen();
        LoadScreen(ScreenName.homeScreen);
    }

    private void ResetAllScreen()
    {
        screenList.ForEach(x => x.DisableScreen());
    }

    public void LoadScreen(ScreenName screenName, params object[] data)
    {
        if (lastLoadedScreen != null)
        {
            lastLoadedScreen.DisableScreen();
        }

        lastLoadedScreen = screenList.Find(x => x.GetScreenName() == screenName);
        if (data != null)
        {
            lastLoadedScreen.SetData(data);
        }
        lastLoadedScreen.EnableScreen();
    }
}
