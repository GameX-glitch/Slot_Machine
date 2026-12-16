using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class LeverController : MonoBehaviour
{
    [SerializeField] private Image leverImage;
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite pulledSprite;
    [SerializeField] private UnityEvent onPulled;

    private Button button;
    private bool isPulled;

    private void Awake()
    {
        button = GetComponent<Button>();
        leverImage.alphaHitTestMinimumThreshold = 0.1f;
        button.onClick.AddListener(Pull);
    }

    public void Pull()
    {
        if (isPulled) return;
        isPulled = true;
        leverImage.sprite = pulledSprite;
        onPulled?.Invoke();
    }

    public void ResetLever()
    {
        isPulled = false;
        leverImage.sprite = idleSprite;
    }
}