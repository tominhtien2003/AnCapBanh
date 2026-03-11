using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
[Serializable]
public class GearToolData
{
    public BloxGear m_gearPrefab;
    public Sprite m_icon;
    public string m_name;
    public int m_adAmount;
    public bool Unlocked;
}
public class Blox_UIToolItem : MonoBehaviour
{
    public bool IsShow => _isShow;

    public Button clickButton;
    [SerializeField] private Image icon, adsImage;
    [SerializeField] private TMP_Text capacityText;

    private GearToolData _data;
    public GearToolData GetItemToolData => _data;

    private bool _isShow;
    private bool _hasAds;

   [Tooltip("-1 = no, 0 = 1")]
    private int _amount = -1;

    public BloxGear m_gear;
    public BloxToolBar m_toolbar;
    public Image m_selectedImage;

    public void Initialise(GearToolData itemToolData, BloxGear gear, int amount, bool saveData = false, bool hasAds = false)
    {
        _hasAds = hasAds;
        adsImage.gameObject.SetActive(hasAds);
        if (amount >= 0)
        {
            _amount = amount;
        }
        m_gear = gear;
        //capacityText.SetText("{0}", _amount + 1);
        _data = itemToolData;
        icon.sprite = itemToolData.m_icon;
        clickButton.onClick.AddListener(OnClickedButton);
        m_selectedImage.enabled = false;
        gear.OnEquipState += SetEquipGraphic;
        Show();
    }

    private void SetEquipGraphic(bool obj)
    {
        m_selectedImage.enabled = obj;
    }

    public void SetCapacityText(int add)
    {

         _amount += add;
        capacityText.SetText("{0}", _amount + 1);
    }

    public void SetCapacityText(int amount, int max)
    {
        capacityText.SetText("{0} / {1}", amount, max);
        capacityText.color = amount != 0 || max != 0 ? Color.white : Color.red;
    }

    void OnClickedButton()
    {
        m_toolbar.SelectTool(this, !m_selectedImage.enabled);
    }
    public bool IsSelected => m_selectedImage.enabled;

    public void Show()
    {
        _isShow = true;
        gameObject.SetActive(true);
    }

    public bool Hide()
    {
        if (_amount > 0)
        {
            _amount--;
            //capacityText.SetText("{0}", _amount + 1);
            return false;
        }
        _amount = -1;
        _isShow = false;
        gameObject.SetActive(false);
        return true;
    }
}
