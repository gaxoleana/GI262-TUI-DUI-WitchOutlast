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

    private readonly InputAction[] useItemActions = new InputAction[3];

    public int Count => items.Count;

    public bool CanUseItems => gameManager.IsRunning && !gameManager.IsPaused && player.CurrentHealth > 0 && Time.timeScale > 0f;

    private void Awake()
    {
        for (int i = 0; i < useItemActions.Length; i++)
        {
            useItemActions[i] = InputSystem.actions.FindAction("Player/UseItem" + (i + 1), true);
        }
    }

    private void OnEnable()
    {
        gameManager.RunStarted += ClearItems;

        foreach (InputAction action in useItemActions)
        {
            action.performed += OnUseItem;
            action.Enable();
        }
    }

    private void OnDisable()
    {
        gameManager.RunStarted -= ClearItems;

        foreach (InputAction action in useItemActions)
        {
            action.performed -= OnUseItem;
            action.Disable();
        }
    }

    private void OnUseItem(InputAction.CallbackContext context)
    {
        for (int i = 0; i < useItemActions.Length; i++)
        {
            if (context.action == useItemActions[i])
            {
                UseItem(i);
                return;
            }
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
