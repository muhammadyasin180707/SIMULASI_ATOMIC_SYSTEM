
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class AtomElementData
{
    public int atomicNumber;
    public string elementName;
    public string symbol;
    public int massNumber;
    public string category;

    public int Proton => atomicNumber;
    public int Neutron => massNumber - atomicNumber;
    public int Electron => atomicNumber;
}

public class AtomElementDatabase : MonoBehaviour
{
    [Header("Database 118 Unsur Kimia")]
    [SerializeField]
    private List<AtomElementData> elements = new List<AtomElementData>();

    public List<AtomElementData> Elements => elements;

    private void Reset()
    {
        Isi118UnsurDefault();
    }

    [ContextMenu("Isi 118 Unsur Default")]
    public void Isi118UnsurDefault()
    {
        string[] data =
        {
            "Hydrogen|H|1",
            "Helium|He|4",
            "Lithium|Li|7",
            "Beryllium|Be|9",
            "Boron|B|11",
            "Carbon|C|12",
            "Nitrogen|N|14",
            "Oxygen|O|16",
            "Fluorine|F|19",
            "Neon|Ne|20",
            "Sodium|Na|23",
            "Magnesium|Mg|24",
            "Aluminium|Al|27",
            "Silicon|Si|28",
            "Phosphorus|P|31",
            "Sulfur|S|32",
            "Chlorine|Cl|35",
            "Argon|Ar|40",
            "Potassium|K|39",
            "Calcium|Ca|40",
            "Scandium|Sc|45",
            "Titanium|Ti|48",
            "Vanadium|V|51",
            "Chromium|Cr|52",
            "Manganese|Mn|55",
            "Iron|Fe|56",
            "Cobalt|Co|59",
            "Nickel|Ni|58",
            "Copper|Cu|64",
            "Zinc|Zn|65",
            "Gallium|Ga|70",
            "Germanium|Ge|73",
            "Arsenic|As|75",
            "Selenium|Se|79",
            "Bromine|Br|80",
            "Krypton|Kr|84",
            "Rubidium|Rb|85",
            "Strontium|Sr|88",
            "Yttrium|Y|89",
            "Zirconium|Zr|91",
            "Niobium|Nb|93",
            "Molybdenum|Mo|96",
            "Technetium|Tc|98",
            "Ruthenium|Ru|101",
            "Rhodium|Rh|103",
            "Palladium|Pd|106",
            "Silver|Ag|108",
            "Cadmium|Cd|112",
            "Indium|In|115",
            "Tin|Sn|119",
            "Antimony|Sb|122",
            "Tellurium|Te|128",
            "Iodine|I|127",
            "Xenon|Xe|131",
            "Caesium|Cs|133",
            "Barium|Ba|138",
            "Lanthanum|La|139",
            "Cerium|Ce|140",
            "Praseodymium|Pr|141",
            "Neodymium|Nd|144",
            "Promethium|Pm|145",
            "Samarium|Sm|150",
            "Europium|Eu|152",
            "Gadolinium|Gd|157",
            "Terbium|Tb|159",
            "Dysprosium|Dy|163",
            "Holmium|Ho|165",
            "Erbium|Er|167",
            "Thulium|Tm|169",
            "Ytterbium|Yb|173",
            "Lutetium|Lu|175",
            "Hafnium|Hf|178",
            "Tantalum|Ta|181",
            "Tungsten|W|184",
            "Rhenium|Re|186",
            "Osmium|Os|190",
            "Iridium|Ir|192",
            "Platinum|Pt|195",
            "Gold|Au|197",
            "Mercury|Hg|201",
            "Thallium|Tl|204",
            "Lead|Pb|207",
            "Bismuth|Bi|209",
            "Polonium|Po|209",
            "Astatine|At|210",
            "Radon|Rn|222",
            "Francium|Fr|223",
            "Radium|Ra|226",
            "Actinium|Ac|227",
            "Thorium|Th|232",
            "Protactinium|Pa|231",
            "Uranium|U|238",
            "Neptunium|Np|237",
            "Plutonium|Pu|244",
            "Americium|Am|243",
            "Curium|Cm|247",
            "Berkelium|Bk|247",
            "Californium|Cf|251",
            "Einsteinium|Es|252",
            "Fermium|Fm|257",
            "Mendelevium|Md|258",
            "Nobelium|No|259",
            "Lawrencium|Lr|266",
            "Rutherfordium|Rf|267",
            "Dubnium|Db|268",
            "Seaborgium|Sg|269",
            "Bohrium|Bh|270",
            "Hassium|Hs|277",
            "Meitnerium|Mt|278",
            "Darmstadtium|Ds|281",
            "Roentgenium|Rg|282",
            "Copernicium|Cn|285",
            "Nihonium|Nh|286",
            "Flerovium|Fl|289",
            "Moscovium|Mc|290",
            "Livermorium|Lv|293",
            "Tennessine|Ts|294",
            "Oganesson|Og|294"
        };

        if (data.Length != 118)
        {
            Debug.LogError("Jumlah data unsur bukan 118!");
            return;
        }

        elements.Clear();

        for (int i = 0; i < data.Length; i++)
        {
            string[] parts = data[i].Split('|');

            AtomElementData element = new AtomElementData();

            element.atomicNumber = i + 1;
            element.elementName = parts[0];
            element.symbol = parts[1];
            element.massNumber = int.Parse(parts[2]);
            element.category = TentukanKategori(element.atomicNumber);

            elements.Add(element);
        }

        Debug.Log("Database berhasil diisi: " +
                  elements.Count + " unsur kimia beserta kategorinya.");
    }

    private string TentukanKategori(int nomor)
    {
        if (new int[] { 1, 6, 7, 8, 15, 16, 34 }.Contains(nomor))
            return "Nonlogam";

        if (new int[] { 2, 10, 18, 36, 54, 86, 118 }.Contains(nomor))
            return "Gas Mulia";

        if (new int[] { 3, 11, 19, 37, 55, 87 }.Contains(nomor))
            return "Logam Alkali";

        if (new int[] { 4, 12, 20, 38, 56, 88 }.Contains(nomor))
            return "Logam Alkali Tanah";

        if (new int[] { 9, 17, 35, 53, 85, 117 }.Contains(nomor))
            return "Halogen";

        if (new int[] { 5, 14, 32, 33, 51, 52, 84 }.Contains(nomor))
            return "Metaloid";

        if (nomor >= 57 && nomor <= 71)
            return "Lantanida";

        if (nomor >= 89 && nomor <= 103)
            return "Aktinida";

        if (new int[] { 13, 31, 49, 50, 81, 82, 83, 113, 114, 115, 116 }
            .Contains(nomor))
            return "Logam Pasca-Transisi";

        if ((nomor >= 21 && nomor <= 30) ||
            (nomor >= 39 && nomor <= 48) ||
            (nomor >= 72 && nomor <= 80) ||
            (nomor >= 104 && nomor <= 112))
            return "Logam Transisi";

        return "Belum diklasifikasikan";
    }

    public AtomElementData GetByAtomicNumber(int number)
    {
        return elements.Find(e => e.atomicNumber == number);
    }

    public AtomElementData GetBySymbol(string symbol)
    {
        return elements.Find(
            e => string.Equals(
                e.symbol,
                symbol,
                StringComparison.OrdinalIgnoreCase
            )
        );
    }
}
