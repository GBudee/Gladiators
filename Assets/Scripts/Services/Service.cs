using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Service : MonoBehaviour
{
    [SerializeField] private Palette _Palette;
    [SerializeField] private DefLookup _DefLookup;

    public static Palette Palette => Instance._Palette;
    public static DefLookup DefLookup => Instance._DefLookup;
    
    private static Service _instance;
    private static Service Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<Service>();
                SceneManager.sceneUnloaded += SceneUnloaded;
                void SceneUnloaded(Scene scene)
                {
                    _instance = null;
                    SceneManager.sceneUnloaded -= SceneUnloaded;
                }
            }
            return _instance;
        }
    }
}
