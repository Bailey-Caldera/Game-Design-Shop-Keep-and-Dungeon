using System;
using System.Linq;
using UnityEngine;

public class RunningShop : MonoBehaviour
{
    private ShopMode shopMode;
    private ShopStats shopStats;
    private SellingItems sellingItem;

    [SerializeField]
    private InventorySO shelf1;
    [SerializeField]
    private InventorySO shelf2;

    // Player action measurement variables
    private int remainingCustomerSpawn;

    // timer variables
    private float timer;
    public float minTime = 2.0f;
    public float maxTime = 5.0f;
    private bool timerRunning = true;

    public static event Action OnNPCBuying;
    public static event Action OnNoNPC;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shopMode = GetComponent<ShopMode>();
        shopStats = GetComponent<ShopStats>();
        sellingItem = GetComponent<SellingItems>();

        timer = UnityEngine.Random.Range(minTime, maxTime);
        remainingCustomerSpawn = GetRemainingConsumer();
    }

    private void OnEnable()
    {
        SellingItems.OnTransactionComplete += ResetTimer;
        SellingItems.OnTransactionComplete += UpdateRemainingConsumer;
    }

    private void OnDisable()
    {
        SellingItems.OnTransactionComplete -= ResetTimer;
        SellingItems.OnTransactionComplete -= UpdateRemainingConsumer;
    }

    // Update is called once per frame
    void Update()
    {
        if (shopMode.activeShopMode == false)
            return;
            
        // No more customers will end running the shop
        if (remainingCustomerSpawn <= 0)
        {
            shopMode.ShopModeOff();
            OnNoNPC?.Invoke();
            return;
        }

        if (timerRunning == true)
        {
            if (timer > 0)
            {
                timer -= Time.deltaTime;
            }
            else
            {
                OnNPCBuying?.Invoke();
                timerRunning = false;
            }
        }
    }

    private void ResetTimer()
    {
        timer = UnityEngine.Random.Range(minTime, maxTime);
        timerRunning = true;
    }

    private int GetRemainingConsumer()
    {
        // Get combine shelf inventory and remove null values
        Item[] possibleItems = shelf1.inventoryItems.Concat(shelf2.inventoryItems).ToArray();
        Item[] cleanPossibleItems = possibleItems.Where(x => x != null).ToArray();

        return cleanPossibleItems.Length;
    }

    private void UpdateRemainingConsumer()
    {
        remainingCustomerSpawn -= 1;
    }
}
