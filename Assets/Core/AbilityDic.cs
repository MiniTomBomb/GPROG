using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using System;
public abstract class Debuff
{
    public int value;
    public bool procOnTick;

    protected Debuff(int passValue)
    {
    }

    public bool expired => value <= 0;

    public abstract void Proc(Combatant target);

    public void Tick(Combatant target)
    {
        if (procOnTick)
        {
            Proc(target);
        }

        value -= 1;

    }
}
public class Bleed : Debuff
{
    public Bleed(int passValue) : base(passValue)
    {
        value = passValue;
        procOnTick = true;
    }

    public override void Proc(Combatant target)
    {
        target.SubHealth(value);
    }
}

public class Stun : Debuff
{
    public Stun(int passValue) : base(passValue)
    {
        value = passValue;
        procOnTick = true;
    }

    public override void Proc(Combatant target)
    {
        target.SetAbility(null);
    }
}
public class AbilitySpec
{
    public float damage;
    public bool greaterThan;
    public float tensionRequirement;
    public float userTensionChange;
    public float victimTensionChange;
    public List<Func<Debuff>> onHitEffects;

    public AbilitySpec(
    float damage,
    bool greaterThan, 
    float tensionRequirement, 
    float userTensionChange, 
    float victimTensionChange, 
    List<Func<Debuff>> onHitEffects)
    {
        this.damage = damage;
        this.greaterThan = greaterThan;
        this.tensionRequirement = tensionRequirement;
        this.userTensionChange = userTensionChange;
        this.victimTensionChange = victimTensionChange;
        this.onHitEffects = onHitEffects;
    }
}
public class AbilityDic
{
    public Dictionary<string, List<AbilitySpec>> combatantAbilities = 
    new Dictionary<string,List<AbilitySpec>>()
    {
        {"Engage", 
        new List<AbilitySpec>
        {
            {new AbilitySpec(10,true,0f,10f,-10f,new List<Func<Debuff>>())},
            {new AbilitySpec(5,true,10f,10f,0f,new List<Func<Debuff>>())},
        }
        },
        {"Stab", 
        new List<AbilitySpec>
        {
            {new AbilitySpec(15,true,20f,0f,-20f,new List<Func<Debuff>>() {() => new Bleed(3),})},
        }
        },
        {"HiltBash", 
        new List<AbilitySpec>
        {
            {new AbilitySpec(5,false,-0f,25f,-10f,new List<Func<Debuff>>() {() => new Stun(1)})},
        }
        },
    };
}

