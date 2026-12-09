
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class GridBackground : MonoBehaviour
{
    [Header("Pengaturan Grid")]
    public int ukuranTekstur = 512;
    public int jarakKotak = 64;
    public int ketebalanGaris = 2;

    [Header("Warna")]
    public Color warnaDasar = new Color32(5, 14, 30, 255);
    public Color warnaGaris = new Color32(22, 55, 85, 255);

    private void Start()
    {
        BuatGrid();
    }

    private void BuatGrid()
    {
        Image image = GetComponent<Image>();

        Texture2D texture = new Texture2D(
            ukuranTekstur,
            ukuranTekstur,
            TextureFormat.RGBA32,
            false
        );

        texture.wrapMode = TextureWrapMode.Repeat;
        texture.filterMode = FilterMode.Point;

        for (int y = 0; y < ukuranTekstur; y++)
        {
            for (int x = 0; x < ukuranTekstur; x++)
            {
                bool garisVertikal = x % jarakKotak < ketebalanGaris;
                bool garisHorizontal = y % jarakKotak < ketebalanGaris;

                texture.SetPixel(
                    x,
                    y,
                    garisVertikal || garisHorizontal
                        ? warnaGaris
                        : warnaDasar
                );
            }
        }

        texture.Apply();

        Sprite sprite = Sprite.Create(
            texture,
            new Rect(0, 0, ukuranTekstur, ukuranTekstur),
            new Vector2(0.5f, 0.5f),
            100
        );

        image.sprite = sprite;
        image.type = Image.Type.Tiled;
        image.color = Color.white;

        // Background tidak boleh menangkap klik mouse.
        image.raycastTarget = false;
    }
}
