using System.Collections.Generic;
using UnityEngine;

public enum BuffType
{
    Speed,
    AttackSpeed
}

public class BuffManager : MonoBehaviour
{
    private class ActiveBuff
    {
        public BuffType type;
        public float amount;
        public float remainingTime;
    }

    private readonly List<ActiveBuff> activeBuffs = new List<ActiveBuff>();

    public float SpeedMultiplier { get { return GetMultiplier(BuffType.Speed); } }
    public float AttackSpeedMultiplier { get { return GetMultiplier(BuffType.AttackSpeed); } }

    private float GetMultiplier(BuffType type)
    {
        foreach (ActiveBuff buff in activeBuffs)
        {
            if (buff.type == type)
            {
                return 1f + buff.amount;
            }
        }

        return 1f;
    }

    public void ApplyBuff(BuffType type, float amount, float duration)
    {
        if (amount <= 0f || duration <= 0f)
        {
            return;
        }

        foreach (ActiveBuff buff in activeBuffs)
        {
            if (buff.type == type)
            {
                buff.amount = Mathf.Max(buff.amount, amount);
                buff.remainingTime += duration;
                return;
            }
        }

        activeBuffs.Add(new ActiveBuff { type = type, amount = amount, remainingTime = duration });
    }

    private void Update()
    {
        if (Time.timeScale <= 0f)
        {
            return;
        }

        for (int i = activeBuffs.Count - 1; i >= 0; i--)
        {
            activeBuffs[i].remainingTime -= Time.deltaTime;

            if (activeBuffs[i].remainingTime <= 0f)
            {
                activeBuffs.RemoveAt(i);
            }
        }
    }

    public void ClearBuffs()
    {
        activeBuffs.Clear();
    }
}
