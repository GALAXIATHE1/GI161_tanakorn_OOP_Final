using UnityEngine;

//Base Class สำหรับ Player กับ Bot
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

    //สำหรับ จ่าย Energy เพื่อเล่น Card บนมือ
    public bool TrySpendingEnergy(int amount)
    {
        if (Energy < amount)
        return false;

        Energy -= amount;
        return true;
    }    

    //สำหรับ refill/refund energy
    public void GainEnergy(int amount)
    {
        Energy = Mathf.Min(MaxEnergy, Energy + amount);
    }

    //เก็บ buff ไว้ใช้
    public void SetChargeBuff(int amount)
    {
        ChargeBuff = amount;
    }
    
    //ใช้ buff
    public int ConsumeChargeBuff()
    {
        int bonus = ChargeBuff;
        ChargeBuff = 0;
        return bonus;
    }
}
