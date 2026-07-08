using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[RequireComponent(typeof(Boss),typeof(StateMachine))]
public class BossController : MonoBehaviour
{
    protected Boss boss;
    public StateMachine sm;
    protected List<string> currentSkills;
    protected Dictionary<string, int> weights;
    protected string currentSkill;
    protected string NextSkill;
    public delegate bool CanSwitchPhase();
    protected List<CanSwitchPhase> phasesSwitch;
    public bool canRotate=true;
    public int faceDir = -1;
    private int choiceIndex=0;

    protected virtual void Awake()
    {
        boss = GetComponent<Boss>();
        sm = GetComponent<StateMachine>();
        currentSkills = new List<string>();
        weights = new();
        phasesSwitch = new List<CanSwitchPhase>();
    }

    protected void AddSkill(string skillName)
    {
        IState skill = boss.skills[skillName];
        currentSkills.Add(skillName);
        sm.states.Add(skillName,skill);
        InitWeight(skillName);
    }
    protected void InitWeight(string skillName)
    {
        int weight;
        if (weights.TryGetValue(skillName, out weight))
        {
            weights[skillName] = 5000;
        }
        else
            weights.Add(skillName, 5000);
    }
    public void SetNextSkill()
    {
        NextSkill = GetNextSkill();
        Debug.Log("next Skill" + NextSkill);
    }
    public string GetNextSkill()
    {
        Debug.Log("start-------------------------");
        Dictionary<string, int> needMod = new();
        int total=0;
        string skill=string.Empty;
        foreach(var weight in weights)
        {
            if (weight.Key == "idle")
                continue;
            if (weight.Value < 2000)
            {
                needMod.Add(weight.Key,weight.Value);//发现技能权重过低时重置
                Debug.Log("added:" + weight.Key);
            }
            Debug.Log(weight.Key + ": " + weight.Value);
            total += weight.Value;
        }

        int random = Random.Range(0, total);
        Debug.Log("total:" + total);
        Debug.Log("Random:" + random);

        for (int i = 0; i <= weights.Count;i++)
        {
            string name = currentSkills[choiceIndex++];
            if (name == "idle")
                continue;
            if (random < weights[name])
            {
                skill = name;
                MyLog.LogPrint("getSkill: ", skill);
                
            }
            else
                random -= weights[name];
            if (choiceIndex >= weights.Count)
                choiceIndex -= weights.Count;
        }
        //foreach (var weight in weights)
        //{
        //    if (weight.Key == "idle")
        //        continue;
        //    if (random < weight.Value)
        //    {
        //        skill = weight.Key;
        //        Debug.Log(skill);
        //    }
        //    else
        //        random -= weight.Value;
        //}
        foreach(var s in needMod)
        {
            weights[s.Key] = 5000;
            Debug.Log("moded:" + s.Key + weights[s.Key]);
        }
        weights[skill] -= 1600;
        Debug.Log("end-------------------------");
        return skill;
    }
    protected string GetSkillName(int index)
    {
        return currentSkills[index];
    }
    public void DoSkill()
    {
        sm.SwitchState(NextSkill);
    }
    private void CheckPhase()
    {
        if (boss.phase == 0)
            return;
        bool canSwitch=phasesSwitch[boss.phase - 1].Invoke();
        if (canSwitch)
            sm.SwitchState("switchState");
    }

    public void FaceToPlayer()
    {
        if(canRotate)
        {
            int dir = boss.GetPlayerDir().x > 0 ? 1 : -1;
            faceDir = dir;
            transform.rotation = Quaternion.Euler(0, 90 + dir * 90, 0);
        }
    }

    
}
