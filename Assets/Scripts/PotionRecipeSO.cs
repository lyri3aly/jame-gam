using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Potion Recipe", menuName = "PotionRecipe")]
public class PotionRecipeSO : ItemSO
{
    public List<IngredientSO> Ingredients;
    public PotionSO Potion;
}