using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class Crosshair : MonoBehaviour
{
    [Header("线条参数")]
    public float lineLength = 10f;
    public float lineThickness = 2f;
    public Color color = Color.green;

    // 存储准心线条以便删除
    private List<GameObject> lines = new List<GameObject>();

    // 初始化时生成准心
    void Start()
    {
        CreateCrosshair();
    }

    // 生成准心（上下左右四条线）
    public void CreateCrosshair()
    {
        if (lines.Count > 0) return; // 避免重复生成

        lines.Add(CreateLine("UpLine", new Vector2(0, lineLength / 2), new Vector2(lineThickness, lineLength)));
        lines.Add(CreateLine("DownLine", new Vector2(0, -lineLength / 2), new Vector2(lineThickness, lineLength)));
        lines.Add(CreateLine("LeftLine", new Vector2(-lineLength / 2, 0), new Vector2(lineLength, lineThickness)));
        lines.Add(CreateLine("RightLine", new Vector2(lineLength / 2, 0), new Vector2(lineLength, lineThickness)));
    }

    // 删除准心（销毁所有生成的线条对象）
    public void DestroyCrosshair()
    {
        foreach (GameObject line in lines)
        {
            if (line != null)
                Destroy(line);
        }
        lines.Clear();
    }

    // 创建一条准心线（指定位置与尺寸）
    private GameObject CreateLine(string name, Vector2 anchoredPos, Vector2 size)
    {
        GameObject line = new GameObject(name);
        line.transform.SetParent(transform, false); // false 保持局部缩放不变
        Image img = line.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;

        RectTransform rect = img.rectTransform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPos;
        rect.sizeDelta = size;

        return line;
    }
}



