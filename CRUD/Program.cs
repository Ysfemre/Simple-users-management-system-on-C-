using CRUD;

List<User> users = new List<User>();
while (true)
{
    Console.Clear();

    #region Menu
    Console.WriteLine("Mini Yönetim Sistemi");
    Console.WriteLine("--------------------");
    Console.WriteLine("1 - Kullanıcı Ekle");
    Console.WriteLine("2 - Kullanıcı Listele");
    Console.WriteLine("3 - Çıkış");
    Console.WriteLine("4 - Kullanıcı Güncelle");
    Console.WriteLine("D - Kullanıcı Sil");

    Console.Write("Seçiminizi yapınız: ");
    string secim = Console.ReadLine().ToUpper();
    #endregion


    #region Kullanıcı Ekleme
    if (secim == "1")
    {
        KullaniciEkle(users);

    }
    #endregion


    #region Kullanıcı Listesi
    else if (secim == "2")
    {
        KullaniciListele(users);
    }
    #endregion


    #region Çıkış
    else if (secim == "3")
    {
        Console.WriteLine("Çıkış Yapıldı.");
        break;
    }
    #endregion


    #region Kullanıcı Güncelleme
    else if (secim == "4")
    {
        KullaniciGuncelle(users);
    }
    #endregion


    #region Kullanıcı Silme
    else if (secim == "D")
    {
        KullaniciSil(users);
    }
    #endregion

}

#region Metotlar
static void KullaniciEkle(List<User> users)
{
    Console.WriteLine("Kullanıcı Ekleme Seçildi");

    User user = new User();

    Console.Write("Ad: ");
    user.Ad = Console.ReadLine();

    Console.Write("Soyad: ");
    user.Soyad = Console.ReadLine();

    user.Id = users.Count + 1;
    users.Add(user);

    Console.WriteLine("Kullanıcı Başarıyla Eklendi... Devam etmek için bir tuşa basınız.");
    Console.WriteLine("-----------------------------------");
    Console.ReadLine();
}
static void KullaniciListele(List<User> users)
{
    if (users.Count == 0)
    {
        Console.WriteLine("Kullanıcı Bulunamadı");
    }
    else
    {
        Console.WriteLine($"{users.Count} adet kullanıcı bulundu.");
        Console.WriteLine("");
        foreach (var u in users)
        {
            Console.WriteLine($"id: {u.Id} - Ad: {u.Ad} - Soyad: {u.Soyad}");
        }
    }
    Console.WriteLine("-------------------------------");
    Console.WriteLine("Devam etmek için bir tuşa basınız.");
    Console.ReadLine();
}
static void KullaniciGuncelle(List<User> users)
{
    if (users.Count == 0)
    {
        Console.WriteLine("Güncellenebilecek kullanıcı yok...");
        Console.ReadLine();
        return;
    }
    else
    {
        Console.Write("Güncellenecek kullanıcının id'sini giriniz: ");
        int id = int.Parse(Console.ReadLine());

        User bulunanUser = users.FirstOrDefault(u => u.Id == id);
        if (bulunanUser == null)
        {
            Console.WriteLine("Bu id'ye sahip kullanıcı bulunamadı...");
        }
        else
        {
            Console.Write("Yeni Ad: ");
            bulunanUser.Ad = Console.ReadLine();

            Console.Write("Yeni Soyad: ");
            bulunanUser.Soyad = Console.ReadLine();

            Console.WriteLine("Kullanıcı başarıyla güncellendi...");
        }
        Console.WriteLine("Devam etmek için bir tuşa basınız...");
        Console.ReadLine();
    }
}
static void KullaniciSil(List<User> users)
{
    if (users.Count == 0) //Eğer kullanıcı sayısı 0 ise durumu
    {
        Console.WriteLine("Silinebilecek kullanıcı bulunamadı...");
        Console.WriteLine("Devam etmek için bir tuşa basınız...");
        Console.ReadLine();
    }
    else //Eğer kullanıcı sayısı 0 değilse durumu
    {
        Console.Write("Silinecek Kullanıcının id'sini giriniz: ");
        int id = int.Parse(Console.ReadLine());  //Girdiğimiz id değeri sayıya çevrilir.
        User silinecekUser = users.FirstOrDefault(u => u.Id == id); //Kullanıcılar arasında gezip girilen id'ye sahip kullanıcıyı arıyoruz.
        if (silinecekUser == null) // Eğer silinecekUser içerisinde silinmesini istediğimiz bir kişi yoksa durumu
        {
            Console.WriteLine("Silinecek kullanıcı bulunamadı...");
            Console.WriteLine("Devam etmek için bir tuşa basınız...");
            Console.ReadLine();
        }
        else //Eğer silinecekUser içerisinde silinmesini istediğimiz bir kişi varsa durumu
        {
            Console.WriteLine($"Silinecek kullanıcı: {silinecekUser.Ad} {silinecekUser.Soyad}");
            Console.Write("Emin misiniz ? (E / H): ");
            string cevap = Console.ReadLine(); //Silinecek kullanıcıdan emin olup olmadığımızı soruyor

            if (cevap.ToUpper() == "E") //Verdiğimiz cevabı büyük harfe çevirip E harfine eşit olup olmadığını sorguluyor.
            {
                users.Remove(silinecekUser); //silinecekUser içerisinde silinmesini istediğimiz bir kullanıcıyı atamıştık. Onu kaldırıyoruzç
                Console.WriteLine("Kullanıcı başarıyla silindi...");
            }
            else
            {
                Console.WriteLine("Silme işlemi iptal edildi...");
            }
        }
        Console.WriteLine("Devam etmek için bir tuşa basınız...");
        Console.ReadLine();
    }
}

#endregion