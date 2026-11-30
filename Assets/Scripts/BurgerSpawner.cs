using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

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

    class Enemy
    {
        public Transform transform;
        public int line;
        public float z;
        public float hopTimer;
    }

    class Bullet
    {
        public Transform transform;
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
    readonly List<Enemy> enemies = new List<Enemy>();
    readonly List<Bullet> bullets = new List<Bullet>();
    Material[] materials;
    Material enemyMaterial;
    Material bulletMaterial;
    int step;
    bool won;
    bool dead;
    float spawnTimer = 0.4f;
    float enemyTimer = 0.4f;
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
        enemyMaterial = Make(Color.red);
        bulletMaterial = Make(Color.yellow);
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

        if (dead)                                      
            return;

        if (!won)
        {
            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0f)
            {
                spawnTimer = 0.75f;
                Spawn();
            }

            enemyTimer -= Time.deltaTime;
            if (enemyTimer <= 0f)
            {
                enemyTimer = 2.5f;
                SpawnEnemy();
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

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            Shoot();

        UpdateEnemies();
        UpdateBullets();
    }

    void Shoot()
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = "Bullet";
        Destroy(go.GetComponent<Collider>());
        go.transform.localScale = Vector3.one * 0.3f;
        go.GetComponent<MeshRenderer>().sharedMaterial = bulletMaterial;
        bullets.Add(new Bullet
        {
            transform = go.transform,
            line = player.lineIndex,
            z = 0f
        });
    }

    void UpdateBullets()
    {
        for (int i = bullets.Count - 1; i >= 0; i--)
        {
            Bullet bullet = bullets[i];
            if (bullet.line >= track.lines.Count)
                bullet.line = 0;

            bullet.z += 15f * Time.deltaTime;
            Vector3 position = track.lines[bullet.line].Midpoint;
            position.z = bullet.z;
            bullet.transform.position = position;

            bool hit = false;
            for (int j = enemies.Count - 1; j >= 0; j--)
            {
                Enemy enemy = enemies[j];
                if (enemy.line == bullet.line && Mathf.Abs(enemy.z - bullet.z) <= 0.6f)
                {
                    Destroy(enemy.transform.gameObject);
                    enemies.RemoveAt(j);
                    hit = true;
                    break;
                }
            }

            if (hit || bullet.z > 10f)
            {
                Destroy(bullet.transform.gameObject);
                bullets.RemoveAt(i);
            }
        }
    }

    void UpdateEnemies()
    {
        foreach (Enemy enemy in enemies)
        {
            if (enemy.line >= track.lines.Count)
                enemy.line = 0;

            enemy.z = Mathf.Max(0f, enemy.z - 1f * Time.deltaTime);

            enemy.hopTimer -= Time.deltaTime;
            if (enemy.hopTimer <= 0f)
            {
                enemy.hopTimer = 1f;
                if (enemy.line < player.lineIndex) enemy.line++;
                else if (enemy.line > player.lineIndex) enemy.line--;
            }

            Vector3 position = track.lines[enemy.line].Midpoint;
            position.z = enemy.z;
            enemy.transform.position = position;

            if (enemy.line == player.lineIndex && enemy.z <= 0.65f)
            {
                dead = true;
                return;
            }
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

     void SpawnEnemy()
     {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Enemy";
        Destroy(go.GetComponent<Collider>());
        go.transform.localScale = Vector3.one * 0.6f;
        go.GetComponent<MeshRenderer>().sharedMaterial = enemyMaterial;
        enemies.Add(new Enemy
        {
            transform = go.transform,
            line = Random.Range(0, track.lines.Count),
            z = 9f,
            hopTimer = 1f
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

        string text;
        if (dead) text = "You died";
        else if (won) text = "You win";
        else text = "Next: " + Order[step];
        GUI.Label(new Rect(24, 18, 480, 50), text, style);
    }
}
