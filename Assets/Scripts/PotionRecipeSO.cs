using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Potion Recipe", menuName = "PotionRecipe")]
public class PotionRecipeSO : ScriptableObject
{
    public List<IngredientSO> RequiredIngredients;
    public PotionSO ResultPotion;
}