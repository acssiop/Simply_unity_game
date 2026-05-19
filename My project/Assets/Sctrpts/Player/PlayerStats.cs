// PlayerStats.cs
using System.Diagnostics;
using UnityEngine;

[System.Serializable]
public class PlayerStats
{
    // ---------- 基础值 ----------
    [Header("力量")]
    public float baseStrength = 5f;
    [Header("敏捷")]
    public float baseAgility = 5f;
    [Header("全局增伤")]
    public float basePercentDmg = 0f;
    [Header("攻速加成")]
    public float baseAttackSpeed = 0f;
    [Header("暴击率")]
    public float baseCritChance = 0.05f;   // 5%
    [Header("范围")]
    public float baseRangeBonus = 0f;       // 范围加成%
    [Header("最大生命值")]
    public float baseMaxHP = 100f;
    [Header("护甲")]
    public float baseArmor = 0f;
    [Header("闪避率")]
    public float baseDodge = 0f;
    [Header("生命再生")]
    public float baseLifeRegen = 0f;    
    [Header("生命窃取")]
    public float baseLifeSteal = 0f;
    [Header("移动速度")]
    public float baseMoveSpeed = 5f;    // 单位/秒
    [Header("拾取范围")]
    public float basePickupRange = 3f;

    // ---------- 加成值（可叠加）----------
    [System.NonSerialized] public float bonusStrength;
    [System.NonSerialized] public float bonusAgility;
    [System.NonSerialized] public float bonusPercentDmg;
    [System.NonSerialized] public float bonusAttackSpeed;
    [System.NonSerialized] public float bonusCritChance;
    [System.NonSerialized] public float bonusRangeBonus;
    [System.NonSerialized] public float bonusMaxHP;
    [System.NonSerialized] public float bonusArmor;
    [System.NonSerialized] public float bonusDodge;
    [System.NonSerialized] public float bonusLifeRegen;
    [System.NonSerialized] public float bonusLifeSteal;
    [System.NonSerialized] public float bonusMoveSpeed;
    [System.NonSerialized] public float bonusPickupRange;

    // ---------- 属性访问器 ----------
    public float Strength => baseStrength + bonusStrength;
    public float Agility => baseAgility + bonusAgility;
    public float PercentDmg => basePercentDmg + bonusPercentDmg;
    public float AttackSpeed => baseAttackSpeed + bonusAttackSpeed;
    public float CritChance => Mathf.Clamp01(baseCritChance + bonusCritChance);
    public float RangeBonus => baseRangeBonus + bonusRangeBonus;
    public float MaxHP => baseMaxHP + bonusMaxHP;
    public float Armor => baseArmor + bonusArmor;
    public float Dodge => Mathf.Clamp01(baseDodge + bonusDodge); // 上限60%
    public float LifeRegen => baseLifeRegen + bonusLifeRegen;
    public float LifeSteal => baseLifeSteal + bonusLifeSteal;
    public float MoveSpeed => baseMoveSpeed + bonusMoveSpeed;
    public float PickupRange => basePickupRange + bonusPickupRange;

    /// <summary>重置所有加成</summary>
    public void ResetBonuses()
    {
        bonusStrength = bonusAgility = bonusPercentDmg = bonusAttackSpeed = 0f;
        bonusCritChance = bonusRangeBonus = bonusMaxHP = bonusArmor = bonusDodge = 0f;
        bonusLifeRegen = bonusLifeSteal = bonusMoveSpeed = bonusPickupRange = 0f;
    }

    /// <summary>应用某个加成</summary>
    public void ApplyBonus(string attrName, float value)
    {
        switch (attrName)
        {
            case "strength": bonusStrength += value; break;
            case "agility": bonusAgility += value; break;
            case "percent_dmg": bonusPercentDmg += value; break;
            case "attack_speed": bonusAttackSpeed += value; break;
            case "crit_chance": bonusCritChance += value; break;
            case "range": bonusRangeBonus += value; break;
            case "max_hp": bonusMaxHP += value; break;
            case "armor": bonusArmor += value; break;
            case "dodge": bonusDodge += value; break;
            case "life_regen": bonusLifeRegen += value; break;
            case "life_steal": bonusLifeSteal += value; break;
            case "move_speed": bonusMoveSpeed += value; break;
            case "pickup_range": bonusPickupRange += value; break;
        }
    }

    /// <summary>移除某个加成</summary>
    public void RemoveBonus(string attrName, float value)
    {
        ApplyBonus(attrName, -value);
    }
}

