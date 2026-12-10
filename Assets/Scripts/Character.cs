using UnityEngine;

public class Character
{
    public string Name {get; private set;}
    public int MaxHp {get; private set;}
    public int Hp {get; private set;}
    public int MaxEnergy {get; private set;}
    public int Energy {get; private set;}
    public int ChargeBuff {get; private set;}

    public bool IsDead()
    {
        return Hp <= 0;
    }

    public Character(string name, int maxHp, int maxEnergy, int startEnergy)
    {
        Name = name;
        MaxHp = maxHp;
        Hp = maxHp;
        MaxEnergy = maxEnergy;
        Energy = startEnergy;
    }

    public void TakeDamage(int amount)
    {
        Hp = Mathf.Max(0, Hp - amount);
    }

    public bool TrySpendingEnergy(int amount)
    {
        if (Energy < amount)
        return false;

        Energy -= amount;
        return true;
    }    

    public void GainEnergy(int amount)
    {
        Energy = Mathf.Min(MaxEnergy, Energy + amount);
    }

    public void SetChargeBuff(int amount)
    {
        ChargeBuff = amount;
    }

    public int ConsumeChargeBuff()
    {
        int bonus = ChargeBuff;
        ChargeBuff = 0;
        return bonus;
    }
}
