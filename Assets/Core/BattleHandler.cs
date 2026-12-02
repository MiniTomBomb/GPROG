using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public enum Team
{
    Player = 0,
    Enemy = 1,
}

public class BattleHandler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private GameObject combatantPrefab;
    private Dictionary<Team,Dictionary<float,Combatant>> combatantDic;
    private Team turnOwner;
    private bool turnReady;
    private AttackHandler attackHandler = new AttackHandler();

    public void playerTurnReady()
    {
        if (turnOwner == Team.Player)
        {
            turnReady = true;
        }
    }


    void createCombatant(Team team, Vector3 spawnPos)
    {
        GameObject newCombatant = Instantiate(combatantPrefab, spawnPos, Quaternion.identity);
        combatantDic[team].Add(combatantDic[team].Count + 1f,newCombatant.GetComponent<Combatant>());
        newCombatant.GetComponent<Combatant>().Init();
    }

    void Start()
    {
        combatantDic = new Dictionary<Team,Dictionary<float,Combatant>>
        {
            { Team.Player, new Dictionary<float, Combatant>()},
            { Team.Enemy,  new Dictionary<float, Combatant>()},
        };

        createCombatant(Team.Player,new Vector3(-3,0,0));
        createCombatant(Team.Enemy,new Vector3(3,0,0));

        turnOwner = Team.Enemy;

        StartCoroutine(TurnStart());

    }
    public void SelectPlayerAbility(string ability)
    {
        combatantDic[Team.Player][1].SetAbility(ability);
    }
    IEnumerator UseAbility(Combatant combatant, Combatant target, string abilityName)
    {
        Debug.Log(abilityName);

        yield return StartCoroutine(attackHandler.ProcessAttack(combatant,target,abilityName));
    }

    IEnumerator TurnStart()
    {
        turnReady = false;
        turnOwner = (Team)(((int)turnOwner + 1) % 2);

        // temporary for playtesting

        if (turnOwner == Team.Enemy)
        {
            if (combatantDic[turnOwner][1].GetTension() <= 0)
            {
                combatantDic[turnOwner][1].SetAbility("HiltBash");
            }
            else
            {
                combatantDic[turnOwner][1].SetAbility("Engage");
            }

            turnReady = true;
        }

        combatantDic[Team.Player][1].SetTarget(combatantDic[Team.Enemy][1]);
        combatantDic[Team.Enemy][1].SetTarget(combatantDic[Team.Player][1]);

        // back to normal code

        yield return new WaitUntil(() => turnReady == true);

        bool teamAlive = false;

        foreach (var content in combatantDic[turnOwner])
        {
            Combatant combatant = content.Value;
            
            combatant.TickDebuffs();

            if (combatant.IsAlive())
            {
                teamAlive = true;
                if (combatant.SelectedAbility() != null)
                {   
                    StartCoroutine(UseAbility(combatant,combatant.GetTarget(),combatant.SelectedAbility()));
                }
            }

        }

        yield return new WaitForSeconds(2f);

        if (teamAlive == false)
        {
            Debug.Log(turnOwner + " Lost!");
        }
        else
        {
            StartCoroutine(TurnStart());
        }

  }
}
