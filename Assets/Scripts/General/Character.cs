using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class Character : MonoBehaviour,ISaveable
{
    private const string WATER = "Water";
    private const string HEALTH = "health";
    private const string POWER = "power";
    public CharacterType characterType = CharacterType.Enemy;
    [Header("基本属性")]
    public float maxHealth;
    public float currentHealth;
    public float maxPower;
    public float currentPower;
    public float powerRecoverSpeed;
    [Header("受伤无敌")]
    public float invulnerableDuration;
    public float invulnerableTimer;
    public bool invulnerable;
    public static event EventHandler<Character> OnHealthChange; 
    public static event EventHandler OnCameraShake;
    public event EventHandler OnDead;
    public event EventHandler<OnTakeDamageArgs> OnTakeDamage;
    public class OnTakeDamageArgs:EventArgs
    {
        public Transform transform;
    }
    private void Start()
    { 
        GameManager.OnNewGameStarted += GameManager_OnNewGameStarted;
        currentHealth = maxHealth;
        currentPower = maxPower;
        OnHealthChange?.Invoke(this, this);
        ISaveable saveable = this;
        saveable.RegisterSaveData();//将当前的Saveable注册到SaveableList里
    }
    
    private void OnDestroy()
    {
        ISaveable saveable = this;
        saveable.UnregisterSaveData();
    }

    private void GameManager_OnNewGameStarted(object sender, EventArgs e)
    {
        currentHealth = maxHealth;
        currentPower = maxPower;
        OnHealthChange?.Invoke(this, this);
    }

    private void Update()
    {
        if (invulnerable)
        {
            invulnerableTimer -= Time.deltaTime;
            if (invulnerableTimer <= 0)
            {
                invulnerable = false;
            }
        }
        if (currentPower < maxPower)
        {
            currentPower += Time.deltaTime * powerRecoverSpeed;
        }
    }

    public void TakeDamage(Attack attacker)
    {
        if (invulnerable) return;
        if (currentHealth == 0) return;
        if (currentHealth - attacker.damage > 0)
        {
           
            Hurt(attacker);
        }
        else
        {
            Die();
        }
        
        OnHealthChange?.Invoke(this, this);
        OnCameraShake?.Invoke(this, EventArgs.Empty);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag(WATER))
        {
            Die();
            OnHealthChange?.Invoke(this, this);
        }
    }
    public void OnSlide(int cost)
    {
        currentPower -= cost;
        OnHealthChange?.Invoke(this,this);
    }
    private void Hurt(Attack attacker)
    {
        currentHealth -= attacker.damage;
        TriggerInvulnerable();
        OnTakeDamage?.Invoke(this, new OnTakeDamageArgs(){ transform = attacker.transform });
    }
    private void Die()
    {
        currentHealth = 0;
        OnDead?.Invoke(this, EventArgs.Empty);
        if (characterType == CharacterType.Player)
        {
            Debug.Log("Player is dead"); 
            GameManager.Instance.CurrentState = GameState.GameOver;
        }
    }
    private void TriggerInvulnerable()
    {
        if (!invulnerable)
        {
            invulnerable = true;
            invulnerableTimer = invulnerableDuration;
        }
    }

    public DataDefination GetDataID()
    {
         return GetComponent<DataDefination>();
    }

    public void GetSaveData(Data data)
    {
        if (characterType == CharacterType.Player)
        {
            data.characterPosDict[GetDataID().ID] = new SerializeVector3(transform.position);;
            data.floatSaveDict[GetDataID().ID+HEALTH] = currentHealth;
            data.floatSaveDict[GetDataID().ID+POWER] = currentPower;
        }
    }

    public void LoadData(Data data)
    {
        //只有Player才会读取 enemy只要没杀死就会回血
        string id = GetDataID().ID;
        if (data.characterPosDict.ContainsKey(id) && characterType == CharacterType.Player)
        {
            if (DataManager.Instance.isLoad)
            {
                transform.position = data.characterPosDict[id].ToVector3();
            }
            currentHealth = data.floatSaveDict[GetDataID().ID + HEALTH];
            currentPower = data.floatSaveDict[GetDataID().ID + POWER];
            DataManager.Instance.isLoad = true;
        }
        OnHealthChange?.Invoke(this,this);
    }
}

