using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class MoneyText : MonoBehaviour
{
    public InventoryManager invMan;
    public TMP_Text moneyText;

    void Update()
    {
        moneyText.text = "Money: " + invMan.playerMoney;
    }
}
