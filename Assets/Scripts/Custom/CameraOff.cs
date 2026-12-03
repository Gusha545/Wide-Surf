using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraOff : MonoBehaviour
{
    public GameObject targetObject;
    public string targetScriptName; // 要查找的脚本类名
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        ToggleScript();
    }
    void ToggleScript()
    {
            MonoBehaviour targetScript = targetObject.GetComponent(targetScriptName) as MonoBehaviour;

            if (targetScript != null)
            {
                targetScript.enabled = false; // 取消或打钩
            }
    }
}
