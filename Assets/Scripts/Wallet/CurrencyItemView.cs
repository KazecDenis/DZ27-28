using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CurrencyItemView : MonoBehaviour
{
    [SerializeField] private Image _icon;
    [SerializeField] private TMP_Text _amountText;
    private IReadOnlyReactiveProperty<int> _currency;

    public void Initialize(IReadOnlyReactiveProperty<int> currency)
    {
        _currency = currency;
        SetAmount(_currency.Value);
        _currency.Changed += SetAmount;
    }

    private void OnDestroy()
    {
        if(_currency == null)
            return;

        _currency.Changed -= SetAmount;
    }
    public void SetAmount(int amount)
    {
        _amountText.text = amount.ToString();
    }

    public void SetIcon(Sprite icon)
    {
        _icon.sprite = icon;
    }
}
