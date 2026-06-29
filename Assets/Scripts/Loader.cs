using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class Loader //静态类
{
    public enum Scene
    {
        MainMenuScene,
        LoadingScene,
        GameScene
    }

    public static Scene targetScene;

    public static void Load(Scene targetScene)
    {
        Loader.targetScene = targetScene; //保存

        SceneManager.LoadScene(Scene.LoadingScene.ToString()); //起码有一帧渲染loading 
    }
    public static void LoaderCallback()
    {
        SceneManager.LoadScene(targetScene.ToString()); //当loadingCallback加载好后 进入game界面 就不会出现点击后卡在主界面的情况
    }
}
