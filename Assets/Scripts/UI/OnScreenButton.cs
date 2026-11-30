using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum OnScreenButtonType
{
    Jump,
    Fire
}

// Touch button for jump or fire. FIRE toggles continuous fire on and off; the label switches
// to AUTO while firing. The ornate sprite itself is never tinted.
public class OnScreenButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public OnScreenButtonType type;
    public Image image;
    public Text label;

    Color normalColor;
    Color pressedColor;

    void Awake()
    {
        if (image == null) return;
        normalColor = image.color;
        pressedColor = new Color(normalColor.r * 0.75f, normalColor.g * 0.75f, normalColor.b * 0.75f,
            Mathf.Min(1f, normalColor.a + 0.2f));
        RefreshState();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (type == OnScreenButtonType.Jump)
        {
            InputBridge.OnScreenJumpHeld = true;
            InputBridge.OnScreenJumpDown = true;
            if (image != null) image.color = pressedColor;
            return;
        }

        // Toggle continuous fire on or off.
        InputBridge.OnScreenFireAuto = !InputBridge.OnScreenFireAuto;
        RefreshState();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (type == OnScreenButtonType.Jump)
        {
            InputBridge.OnScreenJumpHeld = false;
            if (image != null) image.color = normalColor;
            return;
        }

        if (image != null) image.color = normalColor;
        RefreshState();
    }

    void RefreshState()
    {
        if (image != null) image.color = normalColor;

        if (label == null) return;
        bool autoFire = type == OnScreenButtonType.Fire && InputBridge.OnScreenFireAuto;
        label.text = type == OnScreenButtonType.Fire ? (autoFire ? "AUTO" : "FIRE") : "JUMP";
        label.color = autoFire
            ? new Color(1f, 0.78f, 0.25f, 0.95f)
            : new Color(1f, 1f, 1f, 0.92f);
    }
}
