using System;

namespace _Project.Core.Infrastructure.SceneManagement
{
    public interface ISceneLoader
    {
        void LoadScene(string sceneName, Action onLoaded = null);
    }
}