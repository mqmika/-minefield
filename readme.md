minefield

C# ve Windows Forms mimarisi kullanılarak geliştirilmiş, görsel olarak özelleştirilmiş klasik bir Mayın Tarlası oyunudur.

>  **ÖNEMLİ NOT**
> **Bu çalışma, profil aktifliğini ve GitHub üzerindeki etkileşimi artırmak amacıyla sergilenen bir "Aktiflik Projesi"dir.** Ticari bir amaç taşımamaktadır ve üzerinde büyük iddialar barındıran ciddi/kurumsal bir iş segmentinde yer almamaktadır. Geliştiricinin temel programlama pratiklerini ve Git entegrasyon süreçlerini deneyimlemesi amacıyla portfolyoda bulundurulmaktadır.

---

##  Kullanılan Teknolojiler ve Araçlar

Projenin geliştirilmesi ve derlenmesi aşamalarında aşağıdaki teknolojilerden faydalanılmıştır:

* **Dil / Framework:** C# (C-Sharp) & .NET 11.0 (Windows Desktop Sürümü)
* **Arayüz Teknolojisi:** Windows Forms (WinForms)
* **Geliştirme Ortamı:** Visual Studio / VS Code
* **Tasarım unsurları:** Uygulamaya özel entegre edilmiş `.ico` formatında özel logo/ikon çalışması.

---

##  NASİL BUİLD ALİRİM ???

Bu projeyi kendi bilgisayarınızda derleyip çalıştırmak için aşağıdaki adımları sırasıyla uygulayabilirsiniz:

### Gereksinimler:
* Bilgisayarınızda `.NET 11.0 SDK` veya üzeri bir sürümün kurulu olması gerekmektedir.
* Tercihen **Visual Studio** veya **Visual Studio Code** editörlerinden biri.

### BUİLD ALİŞ

#### 1. Yöntem: Visual Studio Kullanarak
1. Bu depoyu (repository) bilgisayarınıza indirin (ZIP olarak indirebilir veya `git clone` yapabilirsiniz).
2. Projenin ana klasöründe bulunan `.csproj` uzantılı proje dosyasını Visual Studio ile açın.
3. Üst menü barında bulunan **Build (Derle)** sekmesine tıklayın.
4. Açılan menüden **Build Solution (Çözümü Derle)** seçeneğini seçin (Kısayol: `Ctrl + Shift + B`).
5. Derleme işlemi bittiğinde, oyunun çalıştırılabilir (`.exe`) dosyası projenizin ana dizinindeki `bin/Debug/...` veya `bin/Release/...` klasörü altında otomatik olarak oluşturulacaktır.

#### 2. Yöntem: Terminal
1. Bilgisayarınızda komut satırını (CMD, PowerShell veya Git Bash) açın.
2. Projenin `.csproj` dosyasının bulunduğu ana dizine gidin (`cd proje-klasor-yolu`).
3. Aşağıdaki komutu yazarak projeyi derleyin:
   ```bash
   dotnet build
