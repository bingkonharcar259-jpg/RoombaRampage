using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UiAudioFeedback : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler,
    IPointerClickHandler,
    ISubmitHandler
{
    private const float HoverScale = 1.04f;
    private const float PressScale = 0.94f;
    private const float AnimationSpeed = 18f;

    private bool hasPlayedHover;
    private bool canAnimateButton;
    private bool isHovered;
    private bool isPressed;
    private float submitPulseRemaining;
    private Vector3 baseScale;
    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        baseScale = transform.localScale;
        canAnimateButton = GetComponent<Button>() != null && rectTransform != null;
    }

    private void Update()
    {
        if (!canAnimateButton)
            return;

        float targetScale = isPressed || submitPulseRemaining > 0f
            ? PressScale
            : isHovered ? HoverScale : 1f;
        float blend = 1f - Mathf.Exp(-AnimationSpeed * Time.unscaledDeltaTime);
        rectTransform.localScale = Vector3.Lerp(rectTransform.localScale, baseScale * targetScale, blend);
        submitPulseRemaining = Mathf.Max(0f, submitPulseRemaining - Time.unscaledDeltaTime);
    }

    private void OnDisable()
    {
        isHovered = false;
        isPressed = false;
        submitPulseRemaining = 0f;
        if (canAnimateButton && rectTransform != null)
            rectTransform.localScale = baseScale;
    }

    public static void AttachToScene()
    {
        Button[] buttons = Object.FindObjectsByType<Button>(FindObjectsInactive.Include);
        for (int i = 0; i < buttons.Length; i++)
            Attach(buttons[i].gameObject);

        Slider[] sliders = Object.FindObjectsByType<Slider>(FindObjectsInactive.Include);
        for (int i = 0; i < sliders.Length; i++)
            Attach(sliders[i].gameObject);
    }

    public static void Attach(GameObject target)
    {
        if (target != null && target.GetComponent<UiAudioFeedback>() == null)
            target.AddComponent<UiAudioFeedback>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = canAnimateButton;
        if (hasPlayedHover)
            return;

        hasPlayedHover = true;
        AudioManager.PlayUiHover();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hasPlayedHover = false;
        isHovered = false;
        isPressed = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = canAnimateButton;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        AudioManager.PlayUiClick();
    }

    public void OnSubmit(BaseEventData eventData)
    {
        if (canAnimateButton)
            submitPulseRemaining = 0.12f;
    }
}
