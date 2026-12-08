using UnityEngine;

[CreateAssetMenu(fileName = "New Ingredient", menuName = "Ingredient")]
public class IngredientSO : ItemSO
{
    public IngredientSO NextState;
    public WorkStationType ProcessType;
}