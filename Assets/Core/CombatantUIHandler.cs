using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CombatantUIHandler : MonoBehaviour
{
    [SerializeField] private Combatant parentCombatant;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Slider tensionSlider;
    [SerializeField] private TMP_Text tensionText;
    [SerializeField] private TMP_Text abilityText;

    // update sprite colors for debuffs
    public void updateSprite()
    {
        if (parentCombatant.GetDebuffs().Exists(d => d is Stun))
        {
            parentCombatant.gameObject.GetComponent<SpriteRenderer>().color = new Vector4 (1f,1f,0.5f,1f);
        }
        else
        {
            parentCombatant.gameObject.GetComponent<SpriteRenderer>().color = new Vector4 (1f,1f,1f,1f);
        }
    }
    public void UpdateHealth()
    {
        healthSlider.value = parentCombatant.GetHealth()/parentCombatant.GetMaxHealth();
    }
    public void UpdateAbility()
    {
        abilityText.text = "Using: " + parentCombatant.SelectedAbility();
    }
    public void UpdateTension()
    {
        tensionSlider.value = (parentCombatant.GetTension() + 50)/100;
        tensionText.text = parentCombatant.GetTension().ToString();

    }
    public void SetCombatant(Combatant combatant)
    {
        if (parentCombatant == null)
        {
            parentCombatant = combatant;
            
            parentCombatant.healthUpdate += UpdateHealth;
            parentCombatant.tensionUpdate += UpdateTension;
            parentCombatant.debuffUpdate += updateSprite;
            parentCombatant.abilityUpdate += UpdateAbility;

            UpdateHealth();
            UpdateTension();
        }
    }

    public void OnDestroy()
    {
        parentCombatant.healthUpdate -= UpdateHealth;
        parentCombatant.tensionUpdate -= UpdateTension;
        parentCombatant.debuffUpdate -= updateSprite;
        parentCombatant.abilityUpdate -= UpdateAbility;
    }



}
