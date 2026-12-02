using UnityEngine;

public enum Ingredient
{
    Bun,
    Patty,
    Tomato,
    Lettuce
}

public static class Ticket
{
    public static readonly Ingredient[] Classic =
    {
        Ingredient.Bun,
        Ingredient.Patty,
        Ingredient.Tomato,
        Ingredient.Lettuce,
        Ingredient.Bun
    };

    public static Ingredient[] recipe;
    public static float timeLeft;
    public static float duration;
    public static int line = -1;
    public static int step;
    public static bool active;
    public static bool ready;

    public static Ingredient[] Current => active && recipe != null && recipe.Length > 0 ? recipe : Classic;

    public static void Begin(Ingredient[] order, float time, int customerLine)
    {
        recipe = order;
        duration = time;
        timeLeft = time;
        line = customerLine;
        step = 0;
        active = true;
        ready = false;
    }

    public static void Clear()
    {
        recipe = null;
        timeLeft = 0f;
        duration = 0f;
        line = -1;
        step = 0;
        active = false;
        ready = false;
    }

    public static Color ColorOf(Ingredient ingredient)
    {
        switch (ingredient)
        {
            case Ingredient.Bun: return new Color(0.86f, 0.69f, 0.42f);
            case Ingredient.Patty: return new Color(0.45f, 0.26f, 0.12f);
            case Ingredient.Tomato: return new Color(0.86f, 0.15f, 0.12f);
            default: return new Color(0.25f, 0.72f, 0.28f);
        }
    }
}
