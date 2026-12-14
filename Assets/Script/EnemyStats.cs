using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using System;

public class EnemyStats : MonoBehaviour
{
    public int CurrentHealt;
    public int MaxHealt;
    public int minDamage;
    public int MaxDamage;
    public int Gold;
    public bool FoundItem;
    public int Speed;
    public int difesa;
   public bool isDie;
   [SerializeField] float maxBar = 100f;
    public List<DropItem> dropItems = new List<DropItem>();
    SpriteChangeColor spriteChangeColor;
    GameManager gameManager;
  [SerializeField]  InventoryManager inventoryManager;
    [SerializeField] EquipConfirmPopupUI equipConfirmPopupUI;
    [SerializeField] EquipmentManager equipmentManager;
    public Image EnemyHealtBar;
    Animator animator;
    Player player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameObject.FindAnyObjectByType<GameManager>();
        player = GameObject.FindAnyObjectByType<Player>();
        spriteChangeColor = GetComponent<SpriteChangeColor>();
        animator = GetComponent<Animator>();
        
       
    }

    // Update is called once per frame
    public void EnemyDie()
    {
        Destroy(gameObject);
    }

    int CalculateDamage(int damage)
    {

        float dannoFinale = damage * (100f / (100f + this.difesa * 2f));
        dannoFinale -= this.difesa * 0.25f;

        return Mathf.Max(1, Mathf.RoundToInt(dannoFinale));
    }
    public void TakeDamage(int damage)
    {
        int calculateDamage = CalculateDamage(damage);
        CurrentHealt -= calculateDamage;
        EnemyHealtBar.fillAmount = CurrentHealt / maxBar;
        gameManager.WriteMessage(player.HeroName + " infligge " + calculateDamage);
        animator.SetTrigger("GetDamage");
        spriteChangeColor.Flash(Color.red);
       
        if (CurrentHealt <= 0)
        {
            isDie = true;
        }
        else
            isDie = false;

    }
    public void CanDropItem()
    {
        for(int i = 0; i < dropItems.Count; i++) {

            int random = UnityEngine.Random.Range(0, 100);

            if (random <= dropItems[i].Chance)
            {
                if (dropItems[i].ItemDrop.itemType == ItemType.Consumabile)
                {
                    inventoryManager.AddItem(dropItems[i].ItemDrop);
                    gameManager.WriteMessage("Ottieni " + dropItems[i].ItemDrop.itemName);
                }
                if (dropItems[i].ItemDrop.itemType == ItemType.Arma)
                {
                   equipConfirmPopupUI.Show(dropItems[i].EquipDrop, equipmentManager, inventoryManager);
                   
                }
                break;
            }


               }
    }

    public void LoadStats(int maxHealt,int minDamage,int maxDamage,int Gold,bool isItem,int speed)
    {
        
        MaxHealt = maxHealt;
        CurrentHealt = maxHealt;
        this.minDamage = minDamage;
        this.MaxDamage = maxDamage;
        this.Gold = Gold;
        FoundItem = isItem;
        this.Speed = speed;
        maxBar = MaxHealt;

    }
    }
[System.Serializable]
public class DropItem
{
    public int Chance;
    public ItemMaking ItemDrop;
    public EquipmentData EquipDrop;
}
   
