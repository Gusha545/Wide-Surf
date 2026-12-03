using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadLevelCtrl : MonoBehaviour
{
    // 假设你有一个名为"LoadButton"的Button组件（需要拖拽到Inspector中）
    public Button loadButton1;
    public Button loadButton2;
    bool hasBeenClicked = false;

    private void Awake()
    {
        Object.DontDestroyOnLoad(base.transform.gameObject);
        
        // 为加载按钮添加点击事件监听
            loadButton1.onClick.AddListener(OnButtonClick1);
        loadButton2.onClick.AddListener(OnButtonClick2);
    }

    // 新增一个公共方法，用于处理按钮点击事件并启动协程
    public void OnButtonClick1()
    {
        if (!hasBeenClicked)
        {
            StartCoroutine(LoadLevelsCoroutine1());
            hasBeenClicked = true;
        }
    }

    public void OnButtonClick2()
    {
        if (!hasBeenClicked)
        {
            StartCoroutine(LoadLevelsCoroutine2());
            hasBeenClicked = true;
        }
    }

    private IEnumerator LoadLevelsCoroutine1()
    {
        yield return SceneManager.LoadSceneAsync("1.0.0");
        Debug.Log("Merge Level Loaded " + Time.frameCount);
        yield return SceneManager.LoadSceneAsync("LazyLoad", LoadSceneMode.Additive);
        Debug.Log("Chunks Level Loaded " + Time.frameCount);
    }

    private IEnumerator LoadLevelsCoroutine2()
    {
        yield return SceneManager.LoadSceneAsync("1.14.0");
        Debug.Log("Merge Level Loaded " + Time.frameCount);
        yield return SceneManager.LoadSceneAsync("LazyLoad", LoadSceneMode.Additive);
        Debug.Log("Chunks Level Loaded " + Time.frameCount);
    }
}