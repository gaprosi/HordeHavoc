using UnityEngine;

public class Crosshair : MonoBehaviour
{
    public float size = 12f;
    public float thickness = 2f;
    public float gap = 4f;

    void Update()
    {
        Cursor.visible = !ShowCrosshair();
    }

    bool ShowCrosshair()
    {
        Vector3 mouse = Input.mousePosition;

        return Application.isFocused &&
               Time.timeScale > 0f &&
               mouse.x >= 0 && mouse.x < Screen.width &&
               mouse.y >= 0 && mouse.y < Screen.height;
    }

    void OnGUI()
    {
        if (!ShowCrosshair() ||
            Event.current.type != EventType.Repaint)
            return;

        float x = Input.mousePosition.x;
        float y = Screen.height - Input.mousePosition.y;

        DrawLine(x - size, y - thickness / 2,
                 size - gap, thickness);

        DrawLine(x + gap, y - thickness / 2,
                 size - gap, thickness);

        DrawLine(x - thickness / 2, y - size,
                 thickness, size - gap);

        DrawLine(x - thickness / 2, y + gap,
                 thickness, size - gap);
    }

    void DrawLine(float x, float y, float w, float h)
    {
        GUI.color = Color.black;

        GUI.DrawTexture(
            new Rect(x - 1, y - 1, w + 2, h + 2),
            Texture2D.whiteTexture);

        GUI.color = Color.white;

        GUI.DrawTexture(
            new Rect(x, y, w, h),
            Texture2D.whiteTexture);
    }

    void OnDisable()
    {
        Cursor.visible = true;
    }
}