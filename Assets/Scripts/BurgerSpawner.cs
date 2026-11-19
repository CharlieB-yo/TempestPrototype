using UnityEngine;
using System.Collections.Generic;

public class BurgerSpawner : MonoBehaviour
{
    enum Ingredient
    {
        Bun,
        Patty,
        Tomato,
        Lettuce,
        Trash
    }

    class Piece
    {
        public Transform transform;
        public Ingredient type;
        public int line;
        public float z;
    }

    static readonly Ingredient[] Order =
    {
        Ingredient.Bun,
        Ingredient.Patty,
        Ingredient.Tomato,
        Ingredient.Lettuce,
        Ingredient.Bun
    };

    Track track;
    Player player;
    readonly List<Piece> pieces = new List<Piece>();
    Material[] materials;
    int step;
    bool won;
    float spawnTimer = 0.4f;
    GUIStyle style;

    void Awake()
    {
        track = FindAnyObjectByType<Track>();
        player = FindAnyObjectByType<Player>();
        materials = new[]
        {
            Make(new Color(0.86f, 0.69f, 0.42f)),
            Make(new Color(0.45f, 0.26f, 0.12f)),
            Make(new Color(0.86f, 0.15f, 0.12f)),
            Make(new Color(0.25f, 0.72f, 0.28f)),
            Make(new Color(0.40f, 0.22f, 0.58f))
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
        if (track == null || player == null || track.lines == null || track.lines.Count == 0)
            return;

        if (!won)
        {
            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0f)
            {
                spawnTimer = 0.75f;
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
            if (!won && touched)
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
        var type = (Ingredient)Random.Range(0, 5);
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
        if (type == Order[step])
        {
            step++;
            won = step >= Order.Length;
        }
        else
            step = 0;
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
        }

        string text = won ? "You win" : "Next: " + Order[step];
        GUI.Label(new Rect(24, 18, 480, 50), text, style);
    }
}
