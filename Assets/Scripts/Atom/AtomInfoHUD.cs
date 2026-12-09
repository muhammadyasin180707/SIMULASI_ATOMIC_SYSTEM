
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AtomInfoHUD : MonoBehaviour
{
    [Header("UI Text References - Informasi Atom")]
    [SerializeField] private TMP_Text textJudulAtom;
    [SerializeField] private TMP_Text textNamaUnsur;
    [SerializeField] private TMP_Text textNomorAtom;
    [SerializeField] private TMP_Text textProtonNeutron;
    [SerializeField] private TMP_Text textElektron;

    [Header("UI Text References - Informasi Unsur")]
    [SerializeField] private TMP_Text textJudulInfoUnsur;
    [SerializeField] private TMP_Text textNamaInfoUnsur;
    [SerializeField] private TMP_Text textSimbolUnsur;
    [SerializeField] private TMP_Text textMassaAtom;
    [SerializeField] private TMP_Text textKategoriUnsur;

    [Header("Element Selection")]
    [SerializeField] private TMP_Dropdown dropdownUnsur;
    [SerializeField] private AtomElementDatabase database;

    [Header("Visual Atom")]
    [SerializeField] private AtomVisualController visualController;

    [Header("Visual Elektron")]
    [SerializeField] private AtomElectronController electronController;

    [Header("Visual Orbit")]
    [SerializeField] private AtomOrbitController orbitController;

    [Header("Initial Element")]
    [SerializeField] private int nomorAtomAwal = 3;

    private void Start()
    {
        TampilkanInformasiAtomAwal();
        SiapkanDropdown();
    }

    private void TampilkanInformasiAtomAwal()
    {
        if (database == null)
        {
            Debug.LogWarning("AtomDatabase belum dihubungkan.");
            return;
        }

        PilihUnsur(nomorAtomAwal);
    }

    private void SiapkanDropdown()
    {
        if (database == null || dropdownUnsur == null)
        {
            Debug.LogWarning(
                "Database atau Dropdown belum dihubungkan."
            );
            return;
        }

        List<string> pilihan = new List<string>();

        foreach (AtomElementData element in database.Elements)
        {
            pilihan.Add(
                element.elementName + " (" + element.symbol + ")"
            );
        }

        dropdownUnsur.ClearOptions();
        dropdownUnsur.AddOptions(pilihan);

        dropdownUnsur.onValueChanged.RemoveListener(
            PilihUnsurDariDropdown
        );

        dropdownUnsur.onValueChanged.AddListener(
            PilihUnsurDariDropdown
        );

        int indexAwal = database.Elements.FindIndex(
            e => e.atomicNumber == nomorAtomAwal
        );

        if (indexAwal >= 0)
        {
            dropdownUnsur.SetValueWithoutNotify(indexAwal);
            dropdownUnsur.RefreshShownValue();
            PilihUnsurDariDropdown(indexAwal);
        }
    }

    public void PilihUnsurDariDropdown(int index)
    {
        if (database == null)
            return;

        if (index < 0 || index >= database.Elements.Count)
            return;

        AtomElementData element = database.Elements[index];

        SetAtomData(
            element.elementName,
            element.atomicNumber,
            element.Proton,
            element.Neutron,
            element.Electron
        );

        PerbaruiInformasiUnsur(element);
        PerbaruiVisualAtom(element);
    }

    public void PilihUnsur(int nomorAtom)
    {
        if (database == null)
            return;

        AtomElementData element =
            database.GetByAtomicNumber(nomorAtom);

        if (element == null)
        {
            Debug.LogWarning(
                "Unsur dengan nomor atom " +
                nomorAtom + " tidak ditemukan."
            );
            return;
        }

        SetAtomData(
            element.elementName,
            element.atomicNumber,
            element.Proton,
            element.Neutron,
            element.Electron
        );

        PerbaruiInformasiUnsur(element);
        PerbaruiVisualAtom(element);
    }

    private void PerbaruiInformasiUnsur(AtomElementData element)
    {
        if (textJudulInfoUnsur != null)
            textJudulInfoUnsur.text = "INFORMASI UNSUR";

        if (textNamaInfoUnsur != null)
            textNamaInfoUnsur.text =
                "Nama: " + element.elementName;

        if (textSimbolUnsur != null)
            textSimbolUnsur.text =
                "Simbol: " + element.symbol;

        if (textMassaAtom != null)
            textMassaAtom.text =
                "Nomor Massa: " + element.massNumber + " u";

        if (textKategoriUnsur != null)
            textKategoriUnsur.text =
                "Kategori: " + element.category;
    }

    private void PerbaruiVisualAtom(AtomElementData element)
    {
        if (visualController != null)
        {
            visualController.TampilkanIntiAtom(element);
        }
        else
        {
            Debug.LogWarning(
                "AtomVisualController belum dihubungkan."
            );
        }

        if (electronController != null)
        {
            electronController.TampilkanElektron(element.Electron);
        }
        else
        {
            Debug.LogWarning(
                "AtomElectronController belum dihubungkan."
            );
        }

        if (orbitController != null)
        {
            orbitController.TampilkanOrbit(element.Electron);
        }
        else
        {
            Debug.LogWarning(
                "AtomOrbitController belum dihubungkan."
            );
        }
    }

    public void SetAtomData(
        string nama,
        int nomor,
        int proton,
        int neutron,
        int elektron)
    {
        if (textJudulAtom != null)
            textJudulAtom.text = "INFORMASI ATOM";

        if (textNamaUnsur != null)
            textNamaUnsur.text = "Unsur: " + nama;

        if (textNomorAtom != null)
            textNomorAtom.text = "Nomor Atom: " + nomor;

        if (textProtonNeutron != null)
            textProtonNeutron.text =
                "Proton: " + proton +
                " | Neutron: " + neutron;

        if (textElektron != null)
            textElektron.text = "Elektron: " + elektron;
    }

    // RESET SIMULASI
    public void ResetSimulasi()
    {
        if (database == null)
        {
            Debug.LogWarning("Database belum dihubungkan.");
            return;
        }

        int indexAwal = database.Elements.FindIndex(
            e => e.atomicNumber == nomorAtomAwal
        );

        if (indexAwal < 0)
        {
            Debug.LogWarning(
                "Unsur awal tidak ditemukan di database."
            );
            return;
        }

        if (dropdownUnsur != null)
        {
            dropdownUnsur.SetValueWithoutNotify(indexAwal);
            dropdownUnsur.RefreshShownValue();
        }

        PilihUnsur(nomorAtomAwal);

        Debug.Log("Simulasi atom berhasil di-reset.");
    }
}
