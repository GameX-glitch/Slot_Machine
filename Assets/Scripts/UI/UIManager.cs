using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private TMP_Text betText;
    //[SerializeField] private TMP_Text winText;
    [SerializeField] private Button spinButton;

    [Header("Popups")]
    [SerializeField] private GameObject winPopup;
    [SerializeField] private TMP_Text winMessageText;
    [SerializeField] private Button winOkButton;
    [SerializeField] private GameObject lossPopup;
    [SerializeField] private Button lossOkButton;
    [SerializeField] private GameObject noBalancePopup;
    [SerializeField] private Button noBalanceOkButton;

    public Button SpinButton => spinButton;

    private void Awake()
    {
        if (winOkButton != null) winOkButton.onClick.AddListener(HidePopups);
        if (lossOkButton != null) lossOkButton.onClick.AddListener(HidePopups);
        if (noBalanceOkButton != null) noBalanceOkButton.onClick.AddListener(HidePopups);
        HidePopups();
    }

    public void ShowBalance(int balance) => balanceText.text = "Balance: " + balance;
    public void ShowBet(int bet) => betText.text = "Bet: " + bet;
    //public void ShowWin(int amount) => winText.text = amount > 0 ? "WIN " + amount + "!" : "";

    public void SetSpinInteractable(bool value)
    {
        if (spinButton != null) spinButton.interactable = value;
    }

    public void ShowWinPopup(int amount)
    {
        winMessageText.text = "Yeh! You win!\nAmount: " + amount;
        winPopup.SetActive(true);
    }

    public void ShowLossPopup()
    {
        lossPopup.SetActive(true);
    }

    public void ShowNoBalancePopup()
    {
        noBalancePopup.SetActive(true);
    }

    public void HidePopups()
    {
        if (winPopup != null) winPopup.SetActive(false);
        if (lossPopup != null) lossPopup.SetActive(false);
        if (noBalancePopup != null) noBalancePopup.SetActive(false);
        
    }
}