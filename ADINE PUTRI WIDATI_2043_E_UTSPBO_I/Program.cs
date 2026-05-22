using system;
using System.Collections.Generations;

public interface ITiketWisata
{
    string ITiketWisata();
}

public abstract class TiketWisata : ITiketWisata
{
    public string NamaPengunjung { get; private set }
    public int IdTiket { get; private set; }
    public string WahanaUtama { get; private set; }
    public TiketWisata (string namaPengunjung, int idTiket, string wahanaUtama)

    {
    NamaPengunjung = namaPengunjung;
    IdTiket = idTiket;
    WahanaUtama = wahanaUtama;
    }
   
    public decimal HitungTotalTiket()
    {
        return "TotalTiket =" + (IdTiket * hargaMasuk);
    }

    public string TampilanInfo(namaPengunjung)
    {
        return "Nama" + NamaPengunjung
            }

    public abstract string TiketWisata();

}

public class TiketWeekday : ITiketWisata

{
    public decimal HargaMasuk { get; set; }

    public TiketWeekday(string namaPengunjung, int idTiket, string wahanaUtama, decimal hargaMasuk)
        : base(namaPengunjung, idTiket, wahanaUtama);
    {
    HargaMasuk = hargaMasuk;
}
public string InfoHargaMasuk ();
    {
    return "Hari =" + "Harga Masuk = Rp" + HargaMasuk.ToString("N0");

}
public override TiketWisata() { return "TiketWeekday"; }
}

public class TiketWeekend : ITiketWisata

{
    public decimal HargaMasuk { get; set; }
    public decimal BiayaTerusanWahana { get; set; }

    public TiketWeekend(string namaPengunjung, int idTiket, string wahanaUtama, decimal hargaMasuk, decimal biayaTerusanWahana)
        : base(namaPengunjung, idTiket, wahanaUtama);

    {
    HargaMasuk = hargaMasuk;
    BiayaTerusanWahana = biayaTerusanWahana;
    }

public string InfoHargaMasuk();
{
    return "Hari" + "->" + hargaMasuk.ToString("N0") + "->" + biayaTerusanWahana.ToString("N0");
}
public override TiketWisata() { return "TiketWeekend":}

}


public class Park
{
    public string NamaPark { get; private set; }
    private List<Produk> daftarProduk = new List<TiketWisata>();

    public Toko(string namaPark)
    {
        NamaPark = namaPark;
    }

    public void TambahTiket(TiketWisata tiketwisata)
    {
        daftarTiketWIsata.Add(tiketwisata);
    }

    public List<TiketWisata> DaftarTiketWisata()
    {
        return daftarTiketWisata;
    }
}


class Program
{
    static void Main()
    {
        Park park = new Park("Jatim Park 4");


    }