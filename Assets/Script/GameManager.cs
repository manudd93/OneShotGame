using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public Tempo tempoCorrente;
    public GameState currentState = GameState.Idle;
    public List<NpcManager> NumeroNpc = new List<NpcManager>();
    public List<EnemyManager> NumeroNemici = new List<EnemyManager>();
    public int Gold;
    public int GoldMaxEarnRandom;
    [SerializeField] TextMeshProUGUI GoldText;
    TextMessage textMessage;
    Player player;
    public float intervallo = 2f; // Secondi di attesa
    [SerializeField] int RandomEventQuest;
    [SerializeField] int RandomEventNpc;

    [SerializeField] int RandomTresure;
    [SerializeField] int RandomEventEnemy;
    [SerializeField] int RandomEventNull;
    int SelectedNpc;
    int SelctedQuest;
    public int SelectedEnemy;
    public GameObject PanelCommand;
    public GameObject PanelCombat;
    public GameObject PanelHome;
    public GameObject PanelArmeria;
    public GameObject PanelBottega;
    public GameObject PanelUpgradeWeapon;
    CombatManager combatManager;
    InventoryManager inventoryManager;
    EquipmentManager equipmentManager;
    EquipConfirmPopupUI popupUI;
    public ItemMaking itemConsumable;
    public EquipmentData itemEquip;
    public EquipmentData armorEquip;
    public EquipmentData SkillEquip;
    public float GameSpeed = 2f;
    ConsumableManager consumableManager;
    [SerializeField] RoomManager roomManager;
    [SerializeField] Wallet wallet;
    bool fast = false;
    [SerializeField] GenerateNPC generateNPC;
    public Transform SearchSpawn;
    GameObject currentNPC;
    GenerateTresure generateTresure;


    // Start is called before the first frame update
    void Start()
    {
        textMessage = GameObject.FindObjectOfType<TextMessage>();
        player = GameObject.FindObjectOfType<Player>();
        consumableManager = GetComponent<ConsumableManager>();
        combatManager = Object.FindAnyObjectByType<CombatManager>();
        generateTresure = GetComponent<GenerateTresure>();
        inventoryManager = GetComponent<InventoryManager>();
        equipmentManager = GetComponent<EquipmentManager>();
        popupUI = GameObject.FindObjectOfType<EquipConfirmPopupUI>();

        GoldText = GameObject.FindGameObjectWithTag("GoldText").GetComponent<TextMeshProUGUI>();
        int npcSelected = UnityEngine.Random.Range(0,NumeroNpc.Capacity);
        Debug.Log(npcSelected);
        GoldText.text = wallet.GetGold().ToString();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            itemEquip.Shuffle();
            popupUI.Show(itemEquip, equipmentManager, inventoryManager);
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            itemEquip.Shuffle();
            popupUI.Show(armorEquip, equipmentManager, inventoryManager);
        }
        if (Input.GetKeyDown(KeyCode.F))
        {
            inventoryManager.AddItem(itemConsumable);
        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            popupUI.Show(SkillEquip, equipmentManager, inventoryManager);
            
        }
    }
    public void CheckChangeRoom(string room)
    {
        if (room == "village")
        {
            if (currentState == GameState.Idle)
            {
                roomManager.ChangeRoom(room);
            }
        }
    }

    public void ChangePanel(int panel)
    {
        switch (panel)
        {
            case 1:
                PanelCommand.gameObject.SetActive(true);
                PanelCombat.gameObject.SetActive(false);
                PanelHome.gameObject.SetActive(false);
                break;

            case 2:

                    PanelCommand.gameObject.SetActive(false);
                    PanelCombat.gameObject.SetActive(true);
                    PanelHome.gameObject.SetActive(false);
               
                break;
            case 3:
                if (currentState == GameState.Idle)
                {
                    PanelCommand.gameObject.SetActive(false);
                    PanelCombat.gameObject.SetActive(false);
                    PanelHome.gameObject.SetActive(true);
                }
                break;
        }
    }

    public void StartExplore()
    {
        if (currentState == GameState.Idle)
        {
            currentState = GameState.Searchig;
            textMessage.ClearText();
            textMessage.WriteText(player.HeroName + " si incammina per la sua strada....");

            roomManager.ChangeRoom("Search");
            TimerWait.EseguiDopo(GameSpeed, Explore);
        }
       

    }
    

    public void Explore()
    {
        if (currentState == GameState.Searchig)
        {
            textMessage.ClearText();
            //textMessage.WriteText(player.HeroName + " incontra " + Atto[AttoNumber].NumeroNpc[0].NameNpc +"...");
            //TimerWait.EseguiDopo(2.5f, NpcExecute);
            int value = 0;
            value = Randomizza();
            

                
            if (value <= RandomEventQuest)
            {
                Quest();
                return;
            }
             if(value <= RandomEventNpc)
            {
                Debug.Log("Parte npc");
                NpcExecute();
                return;
            }
             
             if (value <= RandomTresure)
            {
                Debug.Log("Trovi forziere");
                TresureFound();
                return;
            }
             if (value <= RandomEventEnemy)
            {
                Debug.Log("Parte battaglia");
               TimerWait.EseguiDopo(intervallo,Battle);
                return;
            }
            if (value <= RandomEventNull)
            {
                TimerWait.EseguiDopo(intervallo, NonsuccedeNiente);
                return;
            }



        }
    }
    void EarnGoldExplore()
    {
        int gold = RandoGoldEarn();
        textMessage.ClearText();
        textMessage.WriteText(player.HeroName + " ha trovato a terra " + gold + " Gold");
        AddGold(gold);
        TimerWait.EseguiDopo(intervallo, ReturnGameStateBase);
    }
    public int RandoGoldEarn()
    {
        int gold = UnityEngine.Random.Range(1, GoldMaxEarnRandom);
        return gold;
    }
    
    public int Randomizza()
    {
        int random = UnityEngine.Random.Range(0, 100);
        Debug.Log(random);
        return random;
    }
    public int RandomizzaNpc()
    {
        int npcSelected =0;
         npcSelected=UnityEngine.Random.Range(0, NumeroNpc.Count);
        SelectedNpc = npcSelected;
        Debug.Log(npcSelected);
        return npcSelected;
    }
    public void CreateNpc()
    {
        generateNPC.Generate();
        GameObject Npc=Instantiate(generateNPC.SfxNpc, SearchSpawn.position,generateNPC.SfxNpc.transform.rotation);
        currentNPC = Npc;
        
        
    }
    public int RandomizzaNemico()
    {
        int enemy= UnityEngine.Random.Range(0, NumeroNemici.Count);
        SelectedEnemy = enemy;
        return enemy;
    }
    void Quest()
    {
        textMessage.ClearText();
        textMessage.WriteText(player.HeroName + " non ci sono quest per ora...");
        TimerWait.EseguiDopo(1.5f, ReturnGameStateBase);
    }

   public void Battle()
    {

        currentState = GameState.CombatMode;
        roomManager.ChangeRoom("Combat");
        combatManager.BattleStart();
        ChangePanel(2);
        

    }
   public void StopBattle()
    {
    


        PanelCommand.SetActive(true);
        PanelCombat.SetActive(false);
        ReturnGameStateBase();
    }
   private void NonsuccedeNiente()
    {
        textMessage.ClearText();
        textMessage.WriteText(player.HeroName + " non trova niente di speciale...");
        TimerWait.EseguiDopo(1.5f, ReturnGameStateBase);
      
    }
    public void AddGold(int gold)
    {
        wallet.AddGold(gold);

    }
    public void RemoveGold(int gold)
    {
        wallet.RemoveGold(gold);
    }

    public void RefreshGold()
    {
        GoldText.text = wallet.GetGold().ToString();
    }

    public void DoneNPC()
    {
        TimerWait.EseguiDopo(GameSpeed, ReturnGameStateBase);
    }
    public void DoneTresure()
    {
        TimerWait.EseguiDopo(GameSpeed, ReturnGameStateBase);
    }
    void TresureFound()
    {
        textMessage.ClearText();
        textMessage.WriteText("Hai trovato un forziere vuoi aprirlo?");
        generateTresure.Generate();
    }
    public void NpcExecute()
    {
        CreateNpc();
        generateNPC.ExecuteNpc();
        ////int npc = RandomizzaNpc();
       
        ////textMessage.WriteText(NumeroNpc[npc].NpcMessage);
        ////if (NumeroNpc[SelectedNpc].takeItem)
        ////{
        ////    TimerWait.EseguiDopo(GameSpeed, GetItemNpc);
        ////}
        ////else
        ////{

        ////    TimerWait.EseguiDopo(GameSpeed, NpcNoItem);
        ////}
        ///

       
    }
    void NpcNoItem()
    {
        textMessage.ClearText();
        textMessage.WriteText("Solo un saluto....");
        ReturnGameStateBase();
    }
    void GetItemNpc()
    {
        textMessage.ClearText();
        textMessage.WriteText("Hai ottenuto da "+ NumeroNpc[SelectedNpc].NameNpc + " " + NumeroNpc[SelectedNpc].ItemId);
        TimerWait.EseguiDopo(intervallo, ReturnGameStateBase);
    }

    void ReturnGameStateBase()
    {
        Destroy(currentNPC, 0.1f);
        textMessage.ClearText();
        textMessage.WriteText(player.HeroName + " si incammina....");
        roomManager.ChangeRoom("world");

            currentState = GameState.Idle;
        
    }

    public void WriteMessage(string message)
    {
        textMessage.ClearText();
        textMessage.WriteText(message);
    }

    public void UseConsumable(ItemMaking item, int index)
    {
        consumableManager.UseConsumable(item , index);
    }
    public void SetSkill(EquipmentData skill)
    {
        combatManager.SetSkill(skill);
    }

    public void CloseBottega()
    {
        PanelBottega.SetActive(false);
    }
    public void CloseArmeria()
    {
        PanelArmeria.SetActive(false);
    }

    public void OpenPanelBottega()
    {
        PanelArmeria.SetActive(false);
        PanelBottega.SetActive(true);

    }
    public void OpenPanelArmeria()
    {
        PanelArmeria.SetActive(true);
        PanelBottega.SetActive(false);
    }

    public void OpenUpgradePanel()
    {
        PanelUpgradeWeapon.gameObject.SetActive(true);
        PanelBottega.SetActive(false);
        PanelArmeria.SetActive(false);
    }
    public void ClosePanelUpgrade()
    {
        PanelUpgradeWeapon.SetActive(false);
        PanelBottega.SetActive(false);
        PanelArmeria.SetActive(true);
    }

    public void SpeedUpGame()
    {
        GameSpeed = 1f;
        fast = true;
            Debug.Log("speedup");
    }
 public bool GetSpeedGame()
    {
        return fast;
    }
    public void ReturnNormal()
    {
        GameSpeed = 2f;
        Debug.Log("speedDown");
        fast = false;
    }
}


public enum GameState
{
    Searchig,
    CombatMode,
    ItemShop,
    Quest,
    BossMode,
    Idle


}

public enum Tempo
{
    Giorno,
    Notte
}
