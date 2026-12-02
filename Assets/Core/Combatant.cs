using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using System;

public class Combatant : MonoBehaviour
{
    [SerializeField] private float health;
    [SerializeField] private float maxHealth;
    [SerializeField] private float tension;
    [SerializeField] private List<Debuff> debuffs = new List<Debuff>();
    [SerializeField] private GameObject canvasPrefab;

    public event Action healthUpdate;
    public event Action tensionUpdate;
    public event Action debuffUpdate;
    public event Action abilityUpdate;

    private GameObject uiCanvas;
    private Combatant target;
    private string selectedAbility;
    private bool isAlive;
    public void Init(float health, float tension, List<Debuff> debuffs)
    {
        this.health = health;
        this.maxHealth = health;
        this.tension = tension;
        this.debuffs = debuffs ?? new List<Debuff>();
        this.isAlive = true;

        uiCanvas = Instantiate(canvasPrefab, this.gameObject.transform);

        uiCanvas.GetComponent<CombatantUIHandler>().SetCombatant(this);
    }

    public void Init()
    {
        this.health = 100;
        this.maxHealth = 100;
        this.tension = 0;
        this.debuffs = new List<Debuff>();
        this.isAlive = true;
        
        uiCanvas = Instantiate(canvasPrefab, this.gameObject.transform);
        uiCanvas.GetComponent<CombatantUIHandler>().SetCombatant(this);

    }

    // getters and setters

    public void TickDebuffs()
    {
        foreach (var debuff in debuffs)
        {
            if (debuff.expired != true)
            {
                debuff.Tick(this);
            }
        }

        debuffs.RemoveAll(debuff => debuff.expired);
        debuffUpdate?.Invoke();
    }

    public void SetAbility(string ability)
    {
        selectedAbility = ability;
        abilityUpdate?.Invoke();
    }
    public void InsertDebuff(Debuff debuff)
    {
        this.debuffs.Add(debuff);
        debuffUpdate?.Invoke();
    }

    public void SubHealth(float damage)
    {
        health -= damage;

        if (health <= 0)
        {
            isAlive = false;
            health = 0;

        }

        healthUpdate?.Invoke();
    }

    public void AddTension(float change)
    {
        tension += change;

        if (tension <= -50)
        {
            tension = -50;
        }
        else if (tension >= 50)
        {
            tension = 50;
        }

        tensionUpdate?.Invoke();
    }

    public bool IsAlive()
    {
        return isAlive;
    }

    public string SelectedAbility()
    {
        return selectedAbility;
    }

    public Combatant GetTarget()
    {
        return target;
    }

    public void SetTarget(Combatant passTarget)
    {
        target = passTarget;
    }

    public List<Debuff> GetDebuffs()
    {
        return debuffs;
    }

    public float GetHealth()
    {
        return health;
    }
     public float GetMaxHealth()
    {
        return maxHealth;
    }
   public float GetTension()
    {
        return tension;
    }
    
}

