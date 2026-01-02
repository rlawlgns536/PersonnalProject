using UnityEngine;

public class Make_Something : MonoBehaviour
{
    public static int tree = 0;
    public static int iron = 0;
    public static int coal = 0;
    public static int diamond = 0;

    public static bool HasMaterials(RecipeData recipe)
    {
        return tree >= recipe.needTree &&
               iron >= recipe.needIron &&
               coal >= recipe.needCoal &&
               diamond >= recipe.needDiamond;
    }

    public static void ConsumeMaterials(RecipeData recipe)
    {
        tree -= recipe.needTree;
        iron -= recipe.needIron;
        coal -= recipe.needCoal;
        diamond -= recipe.needDiamond;
    }
}
