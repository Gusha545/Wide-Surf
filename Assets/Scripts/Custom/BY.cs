using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class BY : MonoBehaviour
{
    public Text targetText;
    private const float AlphaStart = 100f; // Alpha起始值（100）
    private const float AlphaEnd1 = 0f; // Alpha第一阶段结束值（50）
    private const float AlphaEnd2 = 100f; // Alpha第二阶段结束值（100）
    private const float Duration = 10f; // 每个阶段过渡所需时间

    void Start()
    {
        if (targetText == null)
        {
            Debug.LogError("未指定目标Text组件，请在Inspector中关联！");
            return;
        }

        StartCoroutine(ChangeTextAlpha());
    }

    IEnumerator ChangeTextAlpha()
    {
        while (true)
        {
            float startTime = Time.time;
            float alphaCurrent = AlphaStart / 255f;

            while (Time.time < startTime + Duration)
            {
                float t = (Time.time - startTime) / Duration;
                alphaCurrent = Mathf.Lerp(AlphaStart / 255f, AlphaEnd1 / 255f, t);
                Color newColor = targetText.color;
                newColor.a = alphaCurrent;
                targetText.color = newColor;

                yield return null;
            }

            // 等待一段时间或直接跳过（这里假设没有等待间隔）

            startTime = Time.time;
            while (Time.time < startTime + Duration)
            {
                float t = (Time.time - startTime) / Duration;
                alphaCurrent = Mathf.Lerp(AlphaEnd1 / 255f, AlphaEnd2 / 255f, t);
                Color newColor = targetText.color;
                newColor.a = alphaCurrent;
                targetText.color = newColor;

                yield return null;
            }
        }
    }
}