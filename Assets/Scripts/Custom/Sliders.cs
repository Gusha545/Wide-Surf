using UnityEngine;
using UnityEngine.UI;

public class Sliders : MonoBehaviour
{
    [SerializeField] private Slider fSlider;
    [SerializeField] private Slider xSlider;
    [SerializeField] private Slider ySlider;
    [SerializeField] private Slider zSlider;
    [SerializeField] private Slider sSlider;

    [SerializeField] private Running runningScript; // 假设Running脚本类名为Running
    [SerializeField] private Game gameScript; // 假设Running脚本类名为Running

    void Start()
    {

        // 设置Slider的范围
        fSlider.minValue = 70f;
        fSlider.maxValue = 150f;
        xSlider.minValue = -100f;
        xSlider.maxValue = 100f;
        ySlider.minValue = -100f;
        ySlider.maxValue = 100f;
        zSlider.minValue = -100f;
        zSlider.maxValue = 100f;
        sSlider.minValue = 0f;
        sSlider.maxValue = 500f;

        // 监听Slider的值改变事件
        fSlider.onValueChanged.AddListener(OnFSliderChanged);
        xSlider.onValueChanged.AddListener(OnXSliderChanged);
        ySlider.onValueChanged.AddListener(OnYSliderChanged);
        zSlider.onValueChanged.AddListener(OnZSliderChanged);
        sSlider.onValueChanged.AddListener(OnSSliderChanged);
        

        // 初始设置
        fSlider.value = 70f; // 同样转换为0-1范围内的值
        xSlider.value = 0f;
        ySlider.value = 33f; // 转换为0-1范围内的值
        zSlider.value = -33f; // 同样转换为0-1范围内的值
        sSlider.value = 110f; // 同样转换为0-1范围内的值
        UpdateCameraOffset();
        UpdateSpeed();
        UpdateFOV();
    }

    void OnXSliderChanged(float value)
    {
        UpdateCameraOffset();
    }

    void OnYSliderChanged(float value)
    {
        UpdateCameraOffset();
    }

    void OnZSliderChanged(float value)
    {
        UpdateCameraOffset();
    }

    void OnSSliderChanged(float value)
    {
        UpdateSpeed();
    }

    void OnFSliderChanged(float value)
    {
        UpdateFOV();
    }

    void UpdateCameraOffset()
    {
        Vector3 newCameraOffset = new Vector3(xSlider.value, ySlider.value, zSlider.value);
        runningScript.cameraOffset = newCameraOffset;
    }

    void UpdateSpeed()
    {
        gameScript.speed.max = sSlider.value;
        gameScript.speed.min = sSlider.value;
    }
    void UpdateFOV()
    {
        runningScript.cameraFOV = fSlider.value;
    }
}