using System.Collections.Generic;
using UnityEngine;

public class Workstation : MonoBehaviour, IInteractable
{
    [Header("References")]
    [SerializeField] private Transform itemHolder;
    [SerializeField] private List<PotionRecipeSO> availableRecipes = new List<PotionRecipeSO>();

    [Header("Station Config")]
    public WorkStationType Type;
    public float ProcessDuration = 2f;

    // Holds a single item on normal stations, OR the finished brewed potion on a Cauldron
    public ItemSO CurrentItem { get; private set; }

    // Used only when Type == WorkStationType.Cauldron to collect ingredients before brewing
    private readonly List<IngredientSO> _cauldronIngredients = new List<IngredientSO>();
    private PotionRecipeSO _activeRecipe;
    private float _timer;

    public bool CanProcessSingleItem =>
        Type != WorkStationType.Cauldron &&
        CurrentItem is IngredientSO ingredient &&
        ingredient.NextState != null &&
        ingredient.ProcessType == Type;

    public void Interact(Player player)
    {
        if (player == null) return;

        // if a finished item/ingredient is sitting ready to be picked up, give it to the player
        if (CurrentItem != null)
        {
            if (player.Pickup(CurrentItem))
            {
                ClearDisplayedItem();
            }
            return;
        }

        // otherwise, try to take an item from the player
        if (!player.Drop(this, out ItemSO droppedItem) || droppedItem == null) return;

        if (Type == WorkStationType.Cauldron)
        {
            HandleCauldronInput(droppedItem, player);
        }
        else
        {
            HandleSingleSlotInput(droppedItem, player);
        }
    }

    private void HandleSingleSlotInput(ItemSO item, Player player)
    {
        if (item is not IngredientSO ingredient) return;

        SetDisplayedItem(ingredient);

        if (CanProcessSingleItem)
        {
            _timer = ProcessDuration;
        }
    }

    private void HandleCauldronInput(ItemSO item, Player player)
    {
        // don't accept new ingredients while a brew timer is already running
        if (_timer > 0f)
        {
            player.Pickup(item);
            return;
        }

        if (item is not IngredientSO ingredient)
        {
            player.Pickup(item);
            return;
        }

        _cauldronIngredients.Add(ingredient);

        // check if current ingredients match a recipe
        PotionRecipeSO matchedRecipe = FindMatchingRecipe(_cauldronIngredients);
        if (matchedRecipe != null)
        {
            _activeRecipe = matchedRecipe;
            _timer = ProcessDuration;
        }
    }

    private PotionRecipeSO FindMatchingRecipe(List<IngredientSO> currentIngredients)
    {
        foreach (PotionRecipeSO recipe in availableRecipes)
        {
            if (recipe == null || recipe.RequiredIngredients == null) continue;
            if (recipe.RequiredIngredients.Count != currentIngredients.Count) continue;

            // copy list so we can match ingredients regardless of drop order
            List<IngredientSO> remaining = new List<IngredientSO>(recipe.RequiredIngredients);
            bool allMatched = true;

            foreach (IngredientSO ing in currentIngredients)
            {
                if (!remaining.Remove(ing))
                {
                    allMatched = false;
                    break;
                }
            }

            if (allMatched) return recipe;
        }

        return null;
    }

    private void Update()
    {
        if (_timer <= 0f) return;

        _timer -= Time.deltaTime;

        if (_timer <= 0f)
        {
            _timer = 0f;
            CompleteProcess();
        }
    }

    private void CompleteProcess()
    {
        if (Type == WorkStationType.Cauldron)
        {
            if (_activeRecipe != null && _activeRecipe.ResultPotion != null)
            {
                _cauldronIngredients.Clear();
                SetDisplayedItem(_activeRecipe.ResultPotion);
                _activeRecipe = null;
            }
            return;
        }

        if (CurrentItem is IngredientSO ingredient && ingredient.NextState != null)
        {
            SetDisplayedItem(ingredient.NextState);
        }
    }

    private void SetDisplayedItem(ItemSO item)
    {
        ClearVisualsOnly();
        CurrentItem = item;

        if (item != null && item.Prefab != null && itemHolder != null)
        {
            Instantiate(item.Prefab, itemHolder, false);
        }
    }

    private void ClearDisplayedItem()
    {
        ClearVisualsOnly();
        CurrentItem = null;
    }

    private void ClearVisualsOnly()
    {
        if (itemHolder == null) return;

        for (int i = itemHolder.childCount - 1; i >= 0; i--)
        {
            Destroy(itemHolder.GetChild(i).gameObject);
        }
    }
}

public enum WorkStationType
{
    Cauldron,
    ChoppingBoard
}