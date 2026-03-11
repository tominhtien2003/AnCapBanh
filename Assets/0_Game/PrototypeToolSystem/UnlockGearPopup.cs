using Cysharp.Text;
using TMPro;
using UnityEngine.UI;

public class UnlockGearPopup : BasePopup
{
    public Image m_previewImage;
    public TMP_Text m_name;
    public TMP_Text m_adAmount;

    public ButtonEffectLogic m_buyButton;
    public ButtonEffectLogic m_cancelButton;

    public GearToolData m_currentToolData;
    public BloxToolBar m_toolBar;
    private IAdAmount m_currentAdAmount;

    public override void InitialiseUI()
    {
        base.InitialiseUI();
        m_buyButton.onClick.AddListener(Buy);
        m_cancelButton.onClick.AddListener(Hide);
        gameObject.SetActive(false);
    }
    void Buy()
    {
        m_currentAdAmount.OnIncrease?.Invoke(m_currentAdAmount);
        SetAdText();
        if (m_currentToolData.Unlocked)
        {
            //TrackingEvent.LogFirebase($"rw_climb_buy_skin_in_map_{m_currentSkinAdAmount.ItemId}", null);
            /* TrackingEvent.LogFirebase($"rw_buy_skin_in_map_game_{GameManager.Instance.MiniGameIndex}", new Parameter[]
             {
                 new Parameter(Consts.SkinID, m_currentSkinAdAmount.ItemId)
             });*/
            Hide();
        }
        
    }
    public void SetGearData(IAdAmount aa, GearToolData data)
    {
        int id = aa.ItemId;
        m_currentAdAmount = aa;
        m_currentToolData = data;
        m_previewImage.sprite = data.m_icon;
        m_name.SetText(data.m_name);
        SetAdText();
    }
    void SetAdText()
    {
        var v = m_toolBar.m_dataHolder.GetItem(m_currentAdAmount);
        m_adAmount.SetTextFormat("GET {0}/{1}", v.Count, v.MaxCount);
    }
}
