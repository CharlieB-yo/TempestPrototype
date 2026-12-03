using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Diner : MonoBehaviour
{
    const int GrillLine = 8;

    class Guest
    {
        public int line;
        public float time;
        public float duration;
        public Ingredient[] recipe;
        public Transform root;
        public Transform bar;
        public bool ordered;
    }

    Track track;
    Player player;
    readonly List<Guest> guests = new List<Guest>();
    Material bodyMaterial;
    Material plateMaterial;
    Material trackMaterial;
    Material barBack;
    Material barFill;
    Material[] colors;
    float spawnTimer = 1.2f;
    bool marked;
    bool restored;

    void Awake()
    {
        track = FindAnyObjectByType<Track>();
        player = FindAnyObjectByType<Player>();
        bodyMaterial = Mat(new Color(0.74f, 0.78f, 0.84f));
        plateMaterial = Mat(Color.white);
        trackMaterial = Mat(new Color(0.55f, 0.28f, 0.12f));
        barBack = Mat(new Color(0.1f, 0.1f, 0.12f));
        barFill = Mat(new Color(0.95f, 0.86f, 0.4f));
        colors = new[]
        {
            Mat(Ticket.ColorOf(Ingredient.Bun)),
            Mat(Ticket.ColorOf(Ingredient.Patty)),
            Mat(Ticket.ColorOf(Ingredient.Tomato)),
            Mat(Ticket.ColorOf(Ingredient.Lettuce))
        };
    }

    static Material Mat(Color color)
    {
        var material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        material.SetColor("_BaseColor", color);
        return material;
    }

    void LateUpdate()
    {
        if (track == null || player == null || track.lines == null || track.lines.Count <= GrillLine)
            return;

        if (!marked)
        {
            marked = true;
            Transform mark = Cube(trackMaterial);
            Vector3 grill = track.lines[GrillLine].Midpoint;
            grill.z = -0.05f;
            mark.position = grill;
            mark.localScale = new Vector3(1.7f, 0.24f, 0.06f);
        }

        if (Ticket.active && !restored)
        {
            restored = true;
            bool found = false;
            for (int i = 0; i < guests.Count; i++)
            {
                if (guests[i].line == Ticket.line)
                    found = true;
            }

            if (!found)
                guests.Add(Build(Ticket.line, Ticket.recipe, Ticket.timeLeft, Ticket.duration, true));
        }

        if (Ticket.active)
        {
            Ticket.timeLeft -= Time.deltaTime;
            if (Ticket.timeLeft <= 0f)
                Ticket.Clear();
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
        {
            if (Ticket.ready && player.lineIndex == Ticket.line)
                Deliver();
            else if (!Ticket.active)
                TakeOrder();
        }

        if (player.lineIndex == GrillLine)
        {
            SceneManager.LoadScene("TrackDemo");
            return;
        }

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f && guests.Count < 3)
        {
            spawnTimer = 3.5f;
            SpawnGuest();
        }

        for (int i = guests.Count - 1; i >= 0; i--)
        {
            Guest guest = guests[i];
            if (guest.ordered)
                guest.time = Ticket.active ? Ticket.timeLeft : 0f;
            else
                guest.time -= Time.deltaTime;
            Place(guest);
            if (guest.time <= 0f)
            {
                if (guest.ordered)
                    Ticket.Clear();
                Destroy(guest.root.gameObject);
                guests.RemoveAt(i);
            }
        }
    }

    void TakeOrder()
    {
        for (int i = 0; i < guests.Count; i++)
        {
            if (guests[i].line != player.lineIndex)
                continue;

            guests[i].ordered = true;
            Ticket.Begin(guests[i].recipe, guests[i].time, guests[i].line);
            return;
        }
    }

    void Deliver()
    {
        for (int i = guests.Count - 1; i >= 0; i--)
        {
            if (guests[i].line != Ticket.line)
                continue;
            Destroy(guests[i].root.gameObject);
            guests.RemoveAt(i);
        }

        Ticket.Clear();
    }

    void SpawnGuest()
    {
        int line = -1;
        for (int n = 0; n < 16; n++)
        {
            int candidate = Random.Range(0, track.lines.Count);
            if (candidate == GrillLine || candidate == GrillLine - 1 || candidate == GrillLine + 1)
                continue;
            if (Ticket.active && candidate == Ticket.line)
                continue;
            bool used = false;
            for (int i = 0; i < guests.Count; i++)
            {
                if (guests[i].line == candidate)
                    used = true;
            }
            if (!used)
            {
                line = candidate;
                break;
            }
        }

        if (line < 0)
            return;

        guests.Add(Build(line, Recipe(), 36f, 36f, false));
    }

    Guest Build(int line, Ingredient[] recipe, float time, float duration, bool ordered)
    {
        Transform root = new GameObject("Customer").transform;
        Ball(bodyMaterial, 0.68f).SetParent(root, false);

        Transform plate = Disc(plateMaterial, 1.35f);
        plate.SetParent(root, false);
        plate.localPosition = new Vector3(0f, 1.2f, -0.02f);

        float spacing = 0.22f;
        float y = 1.2f - (recipe.Length - 1) * spacing * 0.5f;
        for (int i = 0; i < recipe.Length; i++)
        {
            Transform layer = Disc(colors[(int)recipe[i]], 0.42f);
            layer.SetParent(root, false);
            layer.localPosition = new Vector3(0f, y + i * spacing, -0.2f - i * 0.03f);
        }

        Transform back = Cube(barBack);
        back.SetParent(root, false);
        back.localScale = new Vector3(0.96f, 0.12f, 0.04f);
        back.localPosition = new Vector3(0f, -0.52f, 0f);

        Transform bar = Cube(barFill);
        bar.SetParent(root, false);
        bar.name = "Bar";

        return new Guest
        {
            line = line,
            time = time,
            duration = duration,
            recipe = recipe,
            root = root,
            bar = bar,
            ordered = ordered
        };
    }

    static Ingredient[] Recipe()
    {
        bool tomato = Random.value > 0.45f;
        bool lettuce = Random.value > 0.45f;
        var order = new List<Ingredient>
        {
            Ingredient.Bun,
            Ingredient.Patty
        };
        if (tomato)
            order.Add(Ingredient.Tomato);
        if (lettuce)
            order.Add(Ingredient.Lettuce);
        order.Add(Ingredient.Bun);
        return order.ToArray();
    }

    void Place(Guest guest)
    {
        if (guest.line >= track.lines.Count)
            return;

        Vector3 position = track.lines[guest.line].Midpoint;
        position.z = -0.25f;
        guest.root.position = position;

        float fraction = guest.duration <= 0f ? 0f : Mathf.Clamp01(guest.time / guest.duration);
        float width = 0.96f * fraction;
        guest.bar.localScale = new Vector3(Mathf.Max(width, 0.02f), 0.12f, 0.05f);
        guest.bar.localPosition = new Vector3(-0.48f + width * 0.5f, -0.52f, -0.06f);
    }

    void OnGUI()
    {
        if (!Ticket.active)
            return;

        float fraction = Ticket.duration <= 0f ? 0f : Mathf.Clamp01(Ticket.timeLeft / Ticket.duration);
        GUI.color = new Color(0.12f, 0.12f, 0.14f);
        GUI.DrawTexture(new Rect((Screen.width - 220f) * 0.5f, 24, 220, 16), Texture2D.whiteTexture);
        GUI.color = new Color(0.95f, 0.86f, 0.4f);
        GUI.DrawTexture(new Rect((Screen.width - 220f) * 0.5f, 24, 220f * fraction, 16), Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    static Transform Disc(Material material, float diameter)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Destroy(go.GetComponent<Collider>());
        go.GetComponent<MeshRenderer>().sharedMaterial = material;
        go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        go.transform.localScale = new Vector3(diameter, 0.03f, diameter);
        return go.transform;
    }

    static Transform Ball(Material material, float diameter)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Destroy(go.GetComponent<Collider>());
        go.GetComponent<MeshRenderer>().sharedMaterial = material;
        go.transform.localScale = Vector3.one * diameter;
        return go.transform;
    }

    static Transform Cube(Material material)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(go.GetComponent<Collider>());
        go.GetComponent<MeshRenderer>().sharedMaterial = material;
        return go.transform;
    }
}
