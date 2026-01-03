using UnityEngine;


public enum ItemType
{
    None,
    Beef, Bowl, WaterPot,      // 牛肉湯組
    CoffeeBean,      // 咖啡組
    Beans, Curry, PhoneLine,   // 光餐組

    //BeefSoup, Coffee, DormMeal光餐, Bento便當
    BeefSoup, Coffee, DormMeal, Bento // 成品
}


public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public ItemType currentItem = ItemType.None;

    private void Awake()
    {
       
        if (Instance == null)
        {
            Instance = this;
        }
    }
    
   
    void Start()
    {
        Debug.Log("失敗大學：啟動！");
    }
   
    public void PickUpItem(ItemType newItem)
    {
        currentItem = newItem;
      
    }
}