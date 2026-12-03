using UnityEngine;
using System.Collections;

public class BoardChange : MonoBehaviour
{
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private Material[] materials;
    private int currentMaterialIndex = 0;

    void Start()
    {
        if (meshRenderer == null || materials.Length == 0)
        {
            Debug.LogError("请确保Mesh Renderer和Materials已在Inspector中正确设置");
            return;
        }

        StartCoroutine(SwitchMaterial());
    }

    IEnumerator SwitchMaterial()
    {
        while (true)
        {
            meshRenderer.material = materials[currentMaterialIndex];
            currentMaterialIndex = (currentMaterialIndex + 1) % materials.Length; // 确保索引始终在材料数组范围内循环

            yield return new WaitForSeconds(5f); // 每隔5秒切换材质
        }
    }
}