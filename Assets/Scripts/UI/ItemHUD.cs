using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ItemHUD : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private Image[] icons;
    [SerializeField] private Button[] buttons;
    private UnityAction[] clickActions;
    private Color[] defaultDisabledColors;

    private void Awake()
    {
        clickActions = new UnityAction[buttons.Length];
        defaultDisabledColors = new Color[buttons.Length];

        for (int i = 0; i < buttons.Length; i++)
        {
            int slotIndex = i;
            clickActions[i] = () => inventory.UseItem(slotIndex);
            defaultDisabledColors[i] = buttons[i].colors.disabledColor;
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
            Item item = inventory.GetItem(i);
            icons[i].enabled = item != null;

            if (item != null)
            {
                icons[i].sprite = item.Icon;
                icons[i].preserveAspect = true;
            }
        }
    }

    private void LateUpdate()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            Item item = inventory.GetItem(i);
            ColorBlock colors = buttons[i].colors;
            colors.disabledColor = item != null && !item.CanUseManually
                ? colors.normalColor
                : defaultDisabledColors[i];
            buttons[i].colors = colors;
            buttons[i].interactable = inventory.CanUseItem(i);
        }
    }
}
