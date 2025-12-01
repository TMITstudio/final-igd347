using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class DontDestroyOnLoadManager
{
    private static List<GameObject> _ddolObjects = new List<GameObject>();

    public static void AddDontDestroyOnLoad(GameObject go)
    {
        Object.DontDestroyOnLoad(go);
        _ddolObjects.Add(go);
    }

    public static void DestroyAllDDOL()
    {
        foreach (var go in _ddolObjects)
        {
            if (go != null)
            {
                Object.Destroy(go);
            }
        }
        _ddolObjects.Clear();

        SceneManager.LoadScene("MainGame");
        Time.timeScale = 1f;
    }
}
