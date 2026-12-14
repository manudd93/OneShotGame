using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class GenerateTresure : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Transform spawnPoint;
    public GameObject spawnTresureGood;
    public GameObject spawnTresureEvil;
    
    public bool Evil;
    public int EvilTresurePos = 10;
    [SerializeField] GameManager gameManager;

    public GameObject PopupMessage;
     [SerializeField] Animator anim;
    public List<ListObjectFound> objectFounds = new List<ListObjectFound>();
   [SerializeField] InventoryManager inventoryManager;
    GameObject CurrentObject;


    public void Generate()
    {
       
        if (gameManager.currentState == GameState.Searchig)
        {
            int random = UnityEngine.Random.Range(0, 100);
            if (random < EvilTresurePos) Evil = true;

            GameObject tresure = Instantiate(spawnTresureGood, spawnPoint.transform.position, Quaternion.identity);
            CurrentObject = tresure;
            anim = tresure.GetComponent<Animator>();
            
            PopupMessage.SetActive(true);
        }
    }
    void EvilExecute()
    {
        if (Evil)
        {

        }
    }
    public void OnClickYes()
    {
       
        if (Evil) return;
        anim.SetBool("Open",true);
        PopupMessage.SetActive(false);
        int randomfound = UnityEngine.Random.Range(0, 100);
        bool niente = false;
        for(int i = 0; i < objectFounds.Count; i++)
        {
            if (randomfound < objectFounds[i].chance)
            {
                if (objectFounds[i].UnBelNiente==true)
                {
                    Debug.Log("Un bel niente");
                    niente = true;
                    return;
                }
              
                if (objectFounds[i].item.itemType == ItemType.Consumabile)
                {
                    inventoryManager.AddItem(objectFounds[i].item);
                    gameManager.WriteMessage("Hai trovato " + objectFounds[i].item.itemName);
                    gameManager.DoneTresure();
                }

                return;
            }
        }
        if (!niente)
        {
            int gold = gameManager.RandoGoldEarn();
            gameManager.AddGold(gold);
            gameManager.WriteMessage("Hai trovato:" + gold+" Gold");
            
            gameManager.DoneTresure();
        }else if (niente)
        {
            gameManager.WriteMessage("Il Forziere è vuoto");
            gameManager.DoneTresure();
        }
        Destroy(CurrentObject, 4f);


    }

    public void OnClickNo()
    {
        PopupMessage.SetActive(false);
        if (Evil)
        {
            gameManager.WriteMessage("Forse hai fatto la cosa giusta ");
            gameManager.DoneTresure();

        }
        else
        {
            gameManager.WriteMessage("Hai scelto di No");
            gameManager.DoneTresure();
         
        }
        Destroy(CurrentObject,4f);
    }


}
[System.Serializable]
public class ListObjectFound
{
    public int chance;
    public ItemMaking item;
    public bool UnBelNiente=true;

}
