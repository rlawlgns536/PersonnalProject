using UnityEngine;
using TMPro;

public class CraftManager : MonoBehaviour
{
    public RecipeData[] recipes;
    private int currentIndex = 0;

    public TMP_Text recipeText;

    void Start()
    {
        ShowCurrentRecipe();
    }

    public void NextRecipe()
    {
        currentIndex++;
        if (currentIndex >= recipes.Length)
            currentIndex = 0;

        ShowCurrentRecipe();
    }

    public void PrevRecipe()
    {
        currentIndex--;
        if (currentIndex < 0)
            currentIndex = recipes.Length - 1;

        ShowCurrentRecipe();
    }

    public void Craft()
    {
        if (!Make.col)
        {
            Debug.Log("특수 오브젝트 위에 있지 않음");
            return;
        }

        RecipeData recipe = recipes[currentIndex];

        if (!Make_Something.HasMaterials(recipe))
        {
            Debug.Log("재료 부족");
            return;
        }

        Make_Something.ConsumeMaterials(recipe);
        Debug.Log(recipe.itemName + " 제작 완료");

        ShowCurrentRecipe(); // 제작 후 UI 갱신
    }

    void ShowCurrentRecipe()
    {
        RecipeData r = recipes[currentIndex];

        recipeText.text =
            $"<size=120%><b>{r.itemName}</b></size>\n\n" +
            $"나무 : {Make_Something.tree} / {r.needTree}\n" +
            $"철 : {Make_Something.iron} / {r.needIron}\n" +
            $"석탄 : {Make_Something.coal} / {r.needCoal}\n" +
            $"다이아 : {Make_Something.diamond} / {r.needDiamond}";
    }
}
