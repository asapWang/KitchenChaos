using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeliveryResultUI : MonoBehaviour
{
    [SerializeField] private Image imgBK;
    [SerializeField] private Image imgIcon;
    [SerializeField] private Sprite successSprite;
    [SerializeField] private Sprite failSprite;
    [SerializeField] private Color successColor;
    [SerializeField] private Color failColor;
    [SerializeField] private TextMeshProUGUI textMessage;
    private Animator animator;
    private const string POP_UP = "popUp";
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void Start()
    {
        DeliveryManager.Instance.OnDeliveryResult += DeliveryManager_OnDeliveryResult;
        this.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (DeliveryManager.Instance != null)
        {
            DeliveryManager.Instance.OnDeliveryResult -= DeliveryManager_OnDeliveryResult;
        }
    }

    private void DeliveryManager_OnDeliveryResult(DeliveryFeedback feedback)
    {
        this.gameObject.SetActive(true);
        animator.SetTrigger(POP_UP);

        if (feedback.isSuccess)
        {
            imgBK.color = successColor;
            imgIcon.sprite = successSprite;
            textMessage.text = $"{feedback.scoreDelta}\nDELIVERY\nSUCCESS";
        }
        else
        {
            imgBK.color = failColor;
            imgIcon.sprite = failSprite;
            textMessage.text = "DELIVERY\nFAILED";
        }
    }
    
}
