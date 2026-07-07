using System;
using UnityEngine.SceneManagement;

namespace _Project.Core.Infrastructure.SceneManagement
{
    public class SceneLoader : ISceneLoader
    {
        public void LoadScene(string sceneName, Action onLoaded = null)
        {
            var operation = SceneManager.LoadSceneAsync(sceneName);

            operation.completed += _ =>
            {
                onLoaded?.Invoke();
            };
        }
    }
}