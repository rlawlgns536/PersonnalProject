using UnityEngine;

public class ExampleRecipeSetup : MonoBehaviour
{
    public CraftManager craftManager;

    void Awake()
    {
        craftManager.recipes = new RecipeData[]
        {
            new RecipeData
            {
                itemName = "Á¶ÀâÇÑ Ã¶ ¸ùµÕÀÌ",
                needTree = 2,
                needIron = 1,
                needCoal = 0,
                needDiamond = 0
            },
            new RecipeData
            {
                itemName = "¼®Åº È­¿°ºÀ",
                needTree = 2,
                needIron = 0,
                needCoal = 2,
                needDiamond = 0
            },
            new RecipeData
            {
                itemName = "¹«¼è ´Ü°Ë",
                needTree = 0,
                needIron = 2,
                needCoal = 0,
                needDiamond = 0
            },
            new RecipeData
            {
                itemName = "Ã¶Á¦ ÀüÅõµµ³¢",
                needTree = 1,
                needIron = 3,
                needCoal = 1,
                needDiamond = 0
            },
            new RecipeData
            {
                itemName = "¼®Åº Æø¿­ ¸ÁÄ¡",
                needTree = 0,
                needIron = 3,
                needCoal = 3,
                needDiamond = 0
            },
            new RecipeData
            {
                itemName = "´ÙÀÌ¾Æ Ã¶°Ë",
                needTree = 1,
                needIron = 3,
                needCoal = 0,
                needDiamond = 1
            },
            new RecipeData
            {
                itemName = "´ÙÀÌ¾Æ °üÅë Ã¢",
                needTree = 2,
                needIron = 2,
                needCoal = 0,
                needDiamond = 1
            },
            new RecipeData
            {
                itemName = "¿­¾Ð ºí·¹ÀÌµå",
                needTree = 0,
                needIron = 3,
                needCoal = 2,
                needDiamond = 1
            },
            new RecipeData
            {
                itemName = "¿¬¼Ò ¿¬¹ß ¼è³ú",
                needTree = 3,
                needIron = 2,
                needCoal = 2,
                needDiamond = 0
            },
            new RecipeData
            {
                itemName = "´ÙÀÌ¾Æ Á¾°á º´±â",
                needTree = 2,
                needIron = 4,
                needCoal = 3,
                needDiamond = 2
            }
        };
    }
}
