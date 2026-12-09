
using UnityEngine;
using System.Collections.Generic;

public class AtomDatabaseTester : MonoBehaviour
{
    [Header("Referensi Database")]
    [SerializeField] private AtomElementDatabase database;

    [Header("Hasil Pengujian")]
    [SerializeField] private bool pengujianSelesai;

    [ContextMenu("Jalankan Pengujian 118 Unsur")]
    public void JalankanPengujian()
    {
        if (database == null)
        {
            Debug.LogError(
                "PENGUJIAN GAGAL: AtomElementDatabase belum dihubungkan."
            );
            return;
        }

        List<AtomElementData> elements = database.Elements;

        int berhasil = 0;
        int gagal = 0;

        HashSet<int> nomorAtomDitemukan = new HashSet<int>();

        Debug.Log("===== MULAI PENGUJIAN DATABASE 118 UNSUR =====");

        if (elements.Count != 118)
        {
            Debug.LogError(
                "Jumlah unsur tidak sesuai. Ditemukan: " +
                elements.Count
            );
        }

        foreach (AtomElementData element in elements)
        {
            List<string> masalah = new List<string>();

            if (element == null)
            {
                gagal++;
                Debug.LogError("Data unsur ditemukan dalam kondisi NULL.");
                continue;
            }

            int nomor = element.atomicNumber;

            if (nomor < 1 || nomor > 118)
                masalah.Add("Nomor atom di luar rentang 1-118");

            if (!nomorAtomDitemukan.Add(nomor))
                masalah.Add("Nomor atom duplikat");

            if (string.IsNullOrWhiteSpace(element.elementName))
                masalah.Add("Nama unsur kosong");

            if (string.IsNullOrWhiteSpace(element.symbol))
                masalah.Add("Simbol unsur kosong");

            if (string.IsNullOrWhiteSpace(element.category))
                masalah.Add("Kategori unsur kosong");

            if (element.massNumber < nomor)
                masalah.Add("Nomor massa lebih kecil dari nomor atom");

            if (element.Proton != nomor)
                masalah.Add("Jumlah proton tidak sesuai");

            if (element.Electron != nomor)
                masalah.Add("Jumlah elektron tidak sesuai");

            if (element.Neutron != element.massNumber - nomor)
                masalah.Add("Jumlah neutron tidak sesuai");

            if (masalah.Count == 0)
            {
                berhasil++;

                Debug.Log(
                    "LULUS: " + nomor + ". " +
                    element.elementName + " (" +
                    element.symbol + ")"
                );
            }
            else
            {
                gagal++;

                Debug.LogError(
                    "GAGAL: " + element.elementName +
                    " (" + element.symbol + ") - " +
                    string.Join(", ", masalah)
                );
            }
        }

        for (int nomor = 1; nomor <= 118; nomor++)
        {
            if (!nomorAtomDitemukan.Contains(nomor))
            {
                gagal++;

                Debug.LogError(
                    "NOMOR ATOM " + nomor + " TIDAK DITEMUKAN!"
                );
            }
        }

        pengujianSelesai = gagal == 0 && berhasil == 118;

        Debug.Log("===== HASIL PENGUJIAN =====");
        Debug.Log("Jumlah unsur: " + elements.Count);
        Debug.Log("Berhasil: " + berhasil);
        Debug.Log("Gagal: " + gagal);
        Debug.Log(
            pengujianSelesai
            ? "STATUS: SEMUA DATA LULUS"
            : "STATUS: ADA DATA YANG PERLU DIPERIKSA"
        );
        Debug.Log("===========================");
    }
}
