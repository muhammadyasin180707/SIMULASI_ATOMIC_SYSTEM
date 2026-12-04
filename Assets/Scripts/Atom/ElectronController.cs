
using UnityEngine;

public class ElectronController : MonoBehaviour
{
    [Header("Pusat Atom")]
    public Transform pusatAtom;

    [Header("Pengaturan Orbit")]
    [Min(0.1f)]
    public float radiusOrbit = 2.5f;

    [Tooltip("Kecepatan revolusi dalam derajat per detik")]
    public float kecepatanRevolusi = 90f;

    [Tooltip("Sudut awal elektron")]
    public float sudutAwal = 0f;

    [Header("Kontrol Animasi")]
    public bool animasiAktif = true;

    private float sudutSekarang;

    void Start()
    {
        // Memulai elektron dari sudut awal
        sudutSekarang = sudutAwal;

        // Mengatur posisi awal elektron
        PerbaruiPosisi();
    }

    void Update()
    {
        // Jika animasi dinonaktifkan, hentikan pergerakan
        if (!animasiAktif || pusatAtom == null)
            return;

        // Menghitung perubahan sudut berdasarkan waktu
        sudutSekarang += kecepatanRevolusi * Time.deltaTime;

        // Membatasi sudut agar tidak terus membesar
        sudutSekarang %= 360f;

        // Memperbarui posisi elektron
        PerbaruiPosisi();
    }

    void PerbaruiPosisi()
    {
        if (pusatAtom == null)
            return;

        // Mengubah sudut menjadi radian
        float radian = sudutSekarang * Mathf.Deg2Rad;

        // Menghitung koordinat X dan Y
        float x = Mathf.Cos(radian) * radiusOrbit;
        float y = Mathf.Sin(radian) * radiusOrbit;

        // Menentukan posisi elektron terhadap inti atom
        transform.position = pusatAtom.position
                           + new Vector3(x, y, 0f);
    }

    // Mengatur kecepatan dari script lain atau UI
    public void AturKecepatan(float kecepatan)
    {
        kecepatanRevolusi = kecepatan;
    }

    // Mengaktifkan atau menonaktifkan animasi
    public void AturAnimasi(bool aktif)
    {
        animasiAktif = aktif;
    }
}
