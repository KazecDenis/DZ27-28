using System;
using UnityEngine;

[Serializable]
public struct CurrencyIconData
{
    public CurrencyType Type;
    public Sprite Icon;
}

public class WalletView : MonoBehaviour
{
    [SerializeField] private CurrencyItemView _currencyItemPrefab;
    [SerializeField] private Transform _content;
    [SerializeField] private CurrencyIconData[] _currencyIcons;
    public void Initialize(Wallet wallet)
    {
        if (wallet == null)
            return;
            
        foreach (CurrencyType type in Enum.GetValues(typeof(CurrencyType)))
        {
            CurrencyItemView item = Instantiate(_currencyItemPrefab, _content);

            item.Initialize(wallet.GetCurrency(type));
            item.SetIcon(GetIcon(type));
        }
    }
    private Sprite GetIcon(CurrencyType type)
    {
        foreach (CurrencyIconData icon in _currencyIcons)
        {
            if (icon.Type == type)
                return icon.Icon;
        }
            
        return null;
    }
}

  

            


        
         
