using UnityEngine;
using UnityEngine.UI;

public class UiHandler : MonoBehaviour
{
    [SerializeField] private Button turnReady;
    [SerializeField] private BattleHandler battleHandler;
    [SerializeField] private Button engageButton;
    [SerializeField] private Button stabButton;
    [SerializeField] private Button bashButton;

    // adding listeners

    void Start()
    {
        turnReady.onClick.AddListener(TurnButtonClick);
        engageButton.onClick.AddListener(EngageSelect);
        stabButton.onClick.AddListener(StabSelect);
        bashButton.onClick.AddListener(BashSelect);

    }

    // setup buttons

    void TurnButtonClick()
    {
        battleHandler.playerTurnReady();
    }
    void EngageSelect()
    {
        battleHandler.SelectPlayerAbility("Engage");
    }
    void StabSelect()
    {
        battleHandler.SelectPlayerAbility("Stab");
    }
     void BashSelect()
    {
        battleHandler.SelectPlayerAbility("HiltBash");
    }
}
