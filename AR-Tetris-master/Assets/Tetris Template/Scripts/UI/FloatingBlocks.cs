using UnityEngine;

// Faint squares drifting slowly upwards behind the board while the menu is open.
public class FloatingBlocks : MonoBehaviour
{
    public SpriteRenderer[] blocks;
    public float speed = 0.6f;     // board units per second
    public float maxAlpha = 0.08f;

    private float[] drift;
    private float[] spin;
    private float visible;

    void Start()
    {
        drift = new float[blocks.Length];
        spin = new float[blocks.Length];
        for (int i = 0; i < blocks.Length; i++)
        {
            drift[i] = Random.Range(0.5f, 1.3f);
            spin[i] = Random.Range(-12f, 12f);
        }
    }

    void Update()
    {
        Camera cam = Managers.Cam != null ? Managers.Cam.main : null;
        if (cam == null || !cam.orthographic)
            return;

        bool inMenu = Managers.Game.State is MenuState;
        visible = Mathf.MoveTowards(visible, inMenu ? 1f : 0f, Time.unscaledDeltaTime * 2f);

        float halfH = cam.orthographicSize, halfW = halfH * cam.aspect;
        Vector3 c = cam.transform.position;
        for (int i = 0; i < blocks.Length; i++)
        {
            Transform t = blocks[i].transform;
            Vector3 p = t.position + Vector3.up * (speed * drift[i] * Time.unscaledDeltaTime);
            if (p.y > c.y + halfH + 1.5f || p.x < c.x - halfW - 2f || p.x > c.x + halfW + 2f)
                p = new Vector3(c.x + Random.Range(-halfW, halfW), c.y - halfH - 1.5f, p.z);
            t.position = p;
            t.Rotate(0f, 0f, spin[i] * Time.unscaledDeltaTime);

            Color col = blocks[i].color;
            col.a = maxAlpha * visible;
            blocks[i].color = col;
            blocks[i].enabled = visible > 0.001f;
        }
    }
}
