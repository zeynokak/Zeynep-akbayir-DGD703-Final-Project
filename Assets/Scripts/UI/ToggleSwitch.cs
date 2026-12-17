using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class ToggleSwitch : MonoBehaviour
{
    [SerializeField] RectTransform knob;
    [SerializeField] Image track;
    [SerializeField] Color onColor = new Color32(0x9E, 0xCD, 0xBB, 0xFF);
    [SerializeField] Color offColor = new Color32(0xD9, 0xD2, 0xC5, 0xFF);
    [SerializeField] float knobTravel = 34f;

    Toggle toggle;

    void Awake()
    {
        toggle = GetComponent<Toggle>();
        toggle.onValueChanged.AddListener(Animate);
    }

    void OnEnable()
    {
        if (toggle != null) Snap(toggle.isOn);
    }

    public void Snap(bool isOn)
    {
        knob.DOKill();
        track.DOKill();
        knob.anchoredPosition = new Vector2(isOn ? knobTravel : -knobTravel, 0f);
        track.color = isOn ? onColor : offColor;
    }

    void Animate(bool isOn)
    {
        knob.DOKill();
        track.DOKill();
        knob.DOAnchorPosX(isOn ? knobTravel : -knobTravel, 0.25f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
        knob.DOPunchScale(new Vector3(0.25f, -0.15f, 0f), 0.3f, 6).SetUpdate(true).SetLink(gameObject);
        track.DOColor(isOn ? onColor : offColor, 0.2f).SetUpdate(true).SetLink(gameObject);

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayClick();
    }
}
