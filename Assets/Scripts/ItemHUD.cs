using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ItemHUD : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private Image[] icons;
    [SerializeField] private Button[] buttons;
    private UnityAction[] clickActions;

    private void Awake()
    {
        clickActions = new UnityAction[buttons.Length];

        for (int i = 0; i < buttons.Length; i++)
        {
            int slotIndex = i;
            clickActions[i] = () => inventory.UseItem(slotIndex);
        }
    }

    private void OnEnable()
    {
        inventory.Changed += Refresh;

        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].onClick.AddListener(clickActions[i]);
        }

        Refresh();
    }

    private void OnDisable()
    {
        inventory.Changed -= Refresh;

        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].onClick.RemoveListener(clickActions[i]);
        }
    }

    private void Refresh()
    {
        for (int i = 0; i < icons.Length; i++)
        {
            ItemData item = inventory.GetItem(i);
            icons[i].enabled = item != null;

            if (item != null)
            {
                icons[i].sprite = item.Icon;
            }
        }
    }

    private void LateUpdate()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].interactable = inventory.CanUseItem(i);
        }
    }
}
