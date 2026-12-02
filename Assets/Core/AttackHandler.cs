using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using System.Collections;
public class AttackHandler
{
    private AbilityDic abilityDic = new AbilityDic();

    public IEnumerator ProcessAttack(Combatant combatant, Combatant target, string abilityName)
    {
        Debug.Log(abilityName);

        List<AbilitySpec> specList = abilityDic.combatantAbilities[abilityName];

        for (int i = 0; i < specList.Count; i++)
        {
            AbilitySpec spec = specList[i];

            

            if ((spec.greaterThan ? (combatant.GetTension() >= spec.tensionRequirement) : (combatant.GetTension() <= spec.tensionRequirement) ))
            {
                combatant.AddTension(spec.userTensionChange);
                target.AddTension(spec.victimTensionChange);

                Debug.Log(abilityName + " part " + (i + 1) + " used");

                target.SubHealth(spec.damage);

                foreach (var  debuffFactory in spec.onHitEffects)
                {
                    target.InsertDebuff(debuffFactory());
                }

                yield return new WaitForSeconds(0.4f);
            }
        }
    }   

}
