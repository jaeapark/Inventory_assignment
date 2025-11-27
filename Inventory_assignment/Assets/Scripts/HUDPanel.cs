using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HUDLeftPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text idTxt;
    [SerializeField] private TMP_Text lvTxt;
    [SerializeField] private TMP_Text dpnTxt;
    [SerializeField] private Slider hpBar;

    public void SetPlayer(Character player)
    {
        idTxt.text = player.Id;
        lvTxt.text = $"LV. {player.Level}";
        dpnTxt.text = $"엘프소녀입니다.\n어려보이지만\n레벨보다 나이가 많다는 소문이...";

        hpBar.maxValue = player.MaxHp;
        hpBar.value = player.Hp;
    }
}
