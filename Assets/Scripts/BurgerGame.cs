using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class BurgerGame : MonoBehaviour
{
    class Piece
    {
        public Transform transform;
        public Ingredient type;
        public int line;
        public float z;
    }

    Track track;
    Player player;
    readonly List<Piece> pieces = new List<Piece>();
    Material[] materials;
    Ingredient[] recipe;
    int step;
    bool won;
    float spawnTimer = 0.2f;
    GUIStyle style;
    Texture2D dot;

    void Awake()
    {
        track = FindAnyObjectByType<Track>();
        player = FindAnyObjectByType<Player>();
        recipe = Ticket.Current;
        step = Ticket.active ? Ticket.step : 0;
        if (Ticket.ready && recipe != null)
            step = recipe.Length;
        if (track != null)
            track.lockShape = true;
        materials = new[]
        {
            Make(Ticket.ColorOf(Ingredient.Bun)),
            Make(Ticket.ColorOf(Ingredient.Patty)),
            Make(Ticket.ColorOf(Ingredient.Tomato)),
            Make(Ticket.ColorOf(Ingredient.Lettuce))
        };
    }

    static Material Make(Color color)
    {
        var material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        material.SetColor("_BaseColor", color);
        return material;
    }

    void LateUpdate()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.qKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("Diner");
            return;
        }

        if (Ticket.active)
        {
            Ticket.timeLeft -= Time.deltaTime;
            if (Ticket.timeLeft <= 0f)
            {
                Ticket.Clear();
                SceneManager.LoadScene("Diner");
                return;
            }
        }

        if (track == null || player == null || track.lines == null || track.lines.Count == 0)
            return;

        if (!won)
        {
            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0f)
            {
                spawnTimer = 0.62f;
                Spawn();
            }
        }

        for (int i = pieces.Count - 1; i >= 0; i--)
        {
            Piece piece = pieces[i];
            if (piece.line >= track.lines.Count)
                piece.line = 0;

            piece.z -= 3.2f * Time.deltaTime;
            Vector3 position = track.lines[piece.line].Midpoint;
            position.z = piece.z;
            piece.transform.position = position;

            bool touched = piece.line == player.lineIndex && Mathf.Abs(piece.z) <= 0.65f;
            if (!won && !Ticket.ready && touched)
            {
                Collect(piece.type);
                Remove(i);
                continue;
            }

            if (piece.z < -2f)
                Remove(i);
        }
    }

    void Spawn()
    {
        var type = (Ingredient)Random.Range(0, 4);
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = type.ToString();
        Destroy(go.GetComponent<Collider>());
        go.transform.localScale = Vector3.one * 0.7f;
        go.GetComponent<MeshRenderer>().sharedMaterial = materials[(int)type];
        pieces.Add(new Piece
        {
            transform = go.transform,
            type = type,
            line = Random.Range(0, track.lines.Count),
            z = 9f
        });
    }

    void Collect(Ingredient type)
    {
        if (recipe == null || step >= recipe.Length)
            return;

        if (type != recipe[step])
        {
            step = 0;
            if (Ticket.active)
                Ticket.step = 0;
            return;
        }

        step++;
        if (Ticket.active)
            Ticket.step = step;

        if (step < recipe.Length)
            return;

        if (Ticket.active)
            Ticket.ready = true;
        else
            won = true;
    }

    void Remove(int index)
    {
        Destroy(pieces[index].transform.gameObject);
        pieces.RemoveAt(index);
    }

    void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label);
            style.fontSize = 32;
            style.normal.textColor = Color.white;
            style.alignment = TextAnchor.MiddleCenter;
        }

        bool finished = recipe != null && step >= recipe.Length;
        if (!Ticket.active && (won || finished))
        {
            style.normal.textColor = Color.white;
            GUI.Label(new Rect(0f, Screen.height * 0.5f - 25f, Screen.width, 50f), "You win", style);
        }
        else if (!finished && recipe != null && step < recipe.Length)
        {
            style.normal.textColor = Ticket.ColorOf(recipe[step]);
            GUI.Label(new Rect(0f, Screen.height * 0.5f - 25f, Screen.width, 50f), "Next: " + recipe[step], style);
        }

        var leave = new GUIStyle(style);
        leave.fontSize = 22;
        leave.alignment = TextAnchor.LowerRight;
        leave.normal.textColor = Color.white;
        GUI.Label(new Rect(Screen.width - 280f, Screen.height - 52f, 260f, 36f), "Q to leave", leave);

        if (Ticket.active)
        {
            float fraction = Ticket.duration <= 0f ? 0f : Mathf.Clamp01(Ticket.timeLeft / Ticket.duration);
            GUI.color = new Color(0.12f, 0.12f, 0.14f);
            GUI.DrawTexture(new Rect((Screen.width - 220f) * 0.5f, 68, 220, 16), Texture2D.whiteTexture);
            GUI.color = new Color(0.95f, 0.86f, 0.4f);
            GUI.DrawTexture(new Rect((Screen.width - 220f) * 0.5f, 68, 220f * fraction, 16), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        float size = 46f;
        float x = Screen.width - 78f;
        float y = Screen.height * 0.5f + (step - 1) * size * 0.28f;
        for (int i = 0; i < step && recipe != null && i < recipe.Length; i++)
        {
            GUI.color = Ticket.ColorOf(recipe[i]);
            GUI.DrawTexture(new Rect(x, y - i * size * 0.52f, size, size), Dot());
        }

        GUI.color = Color.white;
    }

    Texture2D Dot()
    {
        if (dot != null)
            return dot;

        const int size = 32;
        dot = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float radius = size * 0.5f - 0.5f;
        var center = new Vector2(radius, radius);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                dot.SetPixel(x, y, distance <= radius ? Color.white : Color.clear);
            }
        }

        dot.Apply();
        return dot;
    }
}
