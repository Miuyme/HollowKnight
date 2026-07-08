using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class SaveData
{
    [Serializable]
    public struct PlayerData
    {
        public float maxHealthPoint;
        public float maxMana;
        public float attackSpeed;
        public float attackDamage;
        public float fireBallDamage;
        public float screamDamage;
        public float diveDamage;
    }

    public float time=0;
    public Area saveArea;
    public string lastScene;
    public int checkPointID;
    public PlayerData playerData;

    public static SaveData newSave=new();
    
    private SaveData()
    {
        playerData.maxHealthPoint = 5f;
        playerData.maxMana = 9f;
        playerData.attackDamage = 7f;
        playerData.attackSpeed = 0.3f;
        playerData.fireBallDamage = 0f;
        playerData.screamDamage = 0f;
        playerData.diveDamage = 0f;

        lastScene = "DirtMouth";
        checkPointID = 0;
    }
}
