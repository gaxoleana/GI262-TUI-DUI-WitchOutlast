using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : MonoBehaviour
{
    public event System.Action Changed;

    [SerializeField] private Player player;
    [SerializeField] private GameManager gameManager;
    [SerializeField, Min(1)] private int capacity = 3;
    [SerializeField] private List<ItemData> items = new List<ItemData>();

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

    public ItemData GetItem(int index)
    {
        if (index < 0 || index >= items.Count)
        {
            return null;
        }

        return items[index];
    }

    public bool TryAdd(ItemData item)
    {
        if (item == null || !CanUseItems || items.Count >= capacity)
        {
            return false;
        }

        items.Add(item);
        Changed?.Invoke();
        return true;
    }

    public bool UseItem(int index)
    {
        ItemData item = GetItem(index);

        if (!CanUseItem(index))
        {
            return false;
        }

        items.RemoveAt(index);
        item.Use(player);
        Changed?.Invoke();
        return true;
    }

    public bool CanUseItem(int index)
    {
        ItemData item = GetItem(index);
        return item != null && item.CanUseManually && CanUseItems;
    }

    public bool HasKey(int keyId)
    {
        foreach (ItemData item in items)
        {
            if (item is KeyData key && key.KeyId == keyId)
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
            if (items[i] is KeyData key && key.KeyId == keyId)
            {
                items.RemoveAt(i);
                Changed?.Invoke();
                return true;
            }
        }

        return false;
    }

    private void ClearItems()
    {
        items.Clear();
        Changed?.Invoke();
    }
}
