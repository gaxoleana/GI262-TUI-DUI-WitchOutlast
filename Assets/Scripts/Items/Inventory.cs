using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
    public event System.Action Changed;

    [SerializeField] private Player player;
    [SerializeField] private GameManager gameManager;
    [SerializeField, Min(1)] private int capacity = 3;
    private readonly List<Item> items = new List<Item>();

    private InputAction useItem1;
    private InputAction useItem2;
    private InputAction useItem3;

    public int Count
    {
        get { return items.Count; }
    }

    public bool CanUseItems
    {
        get { return gameManager.IsRunning && !gameManager.IsPaused && player.CurrentHealth > 0 && Time.timeScale > 0f; }
    }

    private void Awake()
    {
        useItem1 = InputSystem.actions.FindAction("Player/UseItem1", true);
        useItem2 = InputSystem.actions.FindAction("Player/UseItem2", true);
        useItem3 = InputSystem.actions.FindAction("Player/UseItem3", true);
    }

    private void OnEnable()
    {
        gameManager.RunStarted += ClearItems;
        useItem1.performed += OnUseItem;
        useItem2.performed += OnUseItem;
        useItem3.performed += OnUseItem;
        useItem1.Enable();
        useItem2.Enable();
        useItem3.Enable();
    }

    private void OnDisable()
    {
        gameManager.RunStarted -= ClearItems;
        useItem1.performed -= OnUseItem;
        useItem2.performed -= OnUseItem;
        useItem3.performed -= OnUseItem;
        useItem1.Disable();
        useItem2.Disable();
        useItem3.Disable();
    }

    private void OnUseItem(InputAction.CallbackContext context)
    {
        if (context.action == useItem1)
        {
            UseItem(0);
        }
        else if (context.action == useItem2)
        {
            UseItem(1);
        }
        else if (context.action == useItem3)
        {
            UseItem(2);
        }
    }

    public Item GetItem(int index)
    {
        if (index < 0 || index >= items.Count)
        {
            return null;
        }

        return items[index];
    }

    public bool TryAdd(Item item)
    {
        if (item == null || item.IsStored || !item.gameObject.scene.IsValid() || !CanUseItems || items.Count >= capacity)
        {
            return false;
        }

        items.Add(item);
        item.Store(this);
        Changed?.Invoke();
        return true;
    }

    public bool UseItem(int index)
    {
        Item item = GetItem(index);

        if (!CanUseItem(index))
        {
            return false;
        }

        items.RemoveAt(index);
        item.Use(player);
        Destroy(item.gameObject);
        Changed?.Invoke();
        return true;
    }

    public bool CanUseItem(int index)
    {
        Item item = GetItem(index);
        return item != null && item.CanUseManually && CanUseItems;
    }

    public bool HasKey(int keyId)
    {
        foreach (Item item in items)
        {
            if (item is KeyItem key && key.KeyId == keyId)
            {
                return true;
            }
        }

        return false;
    }

    public bool TryConsumeKey(int keyId)
    {
        if (!CanUseItems)
        {
            return false;
        }

        for (int i = 0; i < items.Count; i++)
        {
            if (items[i] is KeyItem key && key.KeyId == keyId)
            {
                items.RemoveAt(i);
                Destroy(key.gameObject);
                Changed?.Invoke();
                return true;
            }
        }

        return false;
    }

    private void ClearItems()
    {
        foreach (Item item in items)
        {
            if (item != null)
            {
                Destroy(item.gameObject);
            }
        }

        items.Clear();
        Changed?.Invoke();
    }
}
