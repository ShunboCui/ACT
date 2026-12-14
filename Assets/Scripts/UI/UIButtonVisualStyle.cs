using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Applies the shared button treatment used by the menu and weapon detail
/// panels. The behaviour is intentionally runtime-driven so dynamically
/// instantiated panels receive the same treatment as their prefabs.
/// </summary>
public static class UIButtonVisualStyle
{
    private static readonly Color MainNormal = new Color(0.055f, 0.145f, 0.215f, 0.96f);
    private static readonly Color MainHighlighted = new Color(0.105f, 0.31f, 0.44f, 0.98f);
    private static readonly Color MainPressed = new Color(0.035f, 0.09f, 0.145f, 1f);
    private static readonly Color MainSelected = new Color(0.13f, 0.39f, 0.52f, 1f);

    private static readonly Color ActionNormal = new Color(0.12f, 0.32f, 0.43f, 0.98f);
    private static readonly Color ActionHighlighted = new Color(0.2f, 0.52f, 0.64f, 1f);
    private static readonly Color ActionPressed = new Color(0.07f, 0.2f, 0.28f, 1f);

    private static readonly Color EnhanceNormal = new Color(0.56f, 0.32f, 0.12f, 0.98f);
    private static readonly Color EnhanceHighlighted = new Color(0.82f, 0.54f, 0.19f, 1f);
    private static readonly Color EnhancePressed = new Color(0.36f, 0.18f, 0.06f, 1f);

    private static readonly Color ConfirmNormal = new Color(0.13f, 0.46f, 0.34f, 0.98f);
    private static readonly Color ConfirmHighlighted = new Color(0.22f, 0.68f, 0.48f, 1f);
    private static readonly Color ConfirmPressed = new Color(0.07f, 0.28f, 0.2f, 1f);

    private static readonly Color DangerNormal = new Color(0.48f, 0.14f, 0.16f, 0.98f);
    private static readonly Color DangerHighlighted = new Color(0.72f, 0.23f, 0.23f, 1f);
    private static readonly Color DangerPressed = new Color(0.3f, 0.07f, 0.08f, 1f);

    public static void Apply(Transform panelRoot, bool mainPanel)
    {
        if (panelRoot == null)
        {
            return;
        }

        Button[] buttons = panelRoot.GetComponentsInChildren<Button>(true);
        foreach (Button button in buttons)
        {
            Apply(button, mainPanel);
        }
    }

    private static void Apply(Button button, bool mainPanel)
    {
        string buttonName = button.gameObject.name.ToLowerInvariant();
        Color normal = mainPanel ? MainNormal : ActionNormal;
        Color highlighted = mainPanel ? MainHighlighted : ActionHighlighted;
        Color pressed = mainPanel ? MainPressed : ActionPressed;
        Color selected = mainPanel ? MainSelected : MainHighlighted;

        if (buttonName.Contains("close") || buttonName.Contains("back"))
        {
            normal = Color.white;
            highlighted = new Color(1f, 0.86f, 0.86f, 1f);
            pressed = new Color(0.9f, 0.68f, 0.68f, 1f);
            selected = highlighted;
        }
        else if (buttonName.Contains("enhance") || buttonName.Contains("upgrade"))
        {
            normal = EnhanceNormal;
            highlighted = EnhanceHighlighted;
            pressed = EnhancePressed;
            selected = EnhanceHighlighted;
        }
        else if (buttonName.Contains("confirm") || buttonName.Contains("equip"))
        {
            normal = ConfirmNormal;
            highlighted = ConfirmHighlighted;
            pressed = ConfirmPressed;
            selected = ConfirmHighlighted;
        }
        else if (buttonName.Contains("quit") || buttonName.Contains("delete"))
        {
            normal = DangerNormal;
            highlighted = DangerHighlighted;
            pressed = DangerPressed;
            selected = DangerHighlighted;
        }

        Image image = button.targetGraphic as Image;
        if (image == null)
        {
            image = button.GetComponent<Image>();
        }

        if (image != null)
        {
            image.color = normal;
            if (image.sprite != null && !buttonName.Contains("close") && !buttonName.Contains("back") && image.type == Image.Type.Simple)
            {
                image.type = Image.Type.Sliced;
            }
        }

        ColorBlock colors = button.colors;
        colors.normalColor = normal;
        colors.highlightedColor = highlighted;
        colors.pressedColor = pressed;
        colors.selectedColor = selected;
        colors.disabledColor = new Color(normal.r * 0.65f, normal.g * 0.65f, normal.b * 0.65f, 0.42f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.12f;
        button.colors = colors;
        button.transition = Selectable.Transition.ColorTint;

        Shadow shadow = button.GetComponent<Shadow>();
        if (shadow == null)
        {
            shadow = button.gameObject.AddComponent<Shadow>();
        }
        shadow.effectColor = new Color(0f, 0f, 0f, 0.42f);
        shadow.effectDistance = new Vector2(0f, -4f);
        shadow.useGraphicAlpha = true;

        if (image != null)
        {
            Outline outline = button.GetComponent<Outline>();
            if (outline == null)
            {
                outline = button.gameObject.AddComponent<Outline>();
            }
            outline.effectColor = new Color(0.48f, 0.82f, 0.92f, 0.42f);
            outline.effectDistance = new Vector2(1.25f, 1.25f);
            outline.useGraphicAlpha = true;
        }

        Text[] labels = button.GetComponentsInChildren<Text>(true);
        foreach (Text label in labels)
        {
            label.color = new Color(0.94f, 0.97f, 1f, 1f);
            label.fontStyle = FontStyle.Bold;
            Shadow labelShadow = label.GetComponent<Shadow>();
            if (labelShadow == null)
            {
                labelShadow = label.gameObject.AddComponent<Shadow>();
            }
            labelShadow.effectColor = new Color(0f, 0f, 0f, 0.58f);
            labelShadow.effectDistance = new Vector2(1f, -2f);
            labelShadow.useGraphicAlpha = true;
        }

        UIButtonMotion motion = button.GetComponent<UIButtonMotion>();
        if (motion == null)
        {
            motion = button.gameObject.AddComponent<UIButtonMotion>();
        }
        motion.enabled = true;
    }
}

/// <summary>
/// Gives buttons a small, unscaled hover and press response while a menu is
/// open over a paused game.
/// </summary>
internal sealed class UIButtonMotion : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    private const float HoverScale = 1.035f;
    private const float PressedScale = 0.97f;
    private Vector3 baseScale;
    private Vector3 targetScale;
    private bool pointerInside;

    private void Awake()
    {
        baseScale = transform.localScale;
        targetScale = baseScale;
    }

    private void OnEnable()
    {
        if (baseScale == Vector3.zero)
        {
            baseScale = transform.localScale;
        }
        targetScale = baseScale;
    }

    private void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * 14f);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        pointerInside = true;
        targetScale = baseScale * HoverScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        pointerInside = false;
        targetScale = baseScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        targetScale = baseScale * PressedScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        targetScale = pointerInside ? baseScale * HoverScale : baseScale;
    }

    private void OnDisable()
    {
        pointerInside = false;
        transform.localScale = baseScale;
    }
}
