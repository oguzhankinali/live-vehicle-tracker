# Canlı Araç Takip Platformu

Norveç'teki toplu taşıma araçlarını gerçek zamanlı haritada gösteren, son üç saatlik hareketlerini saklayan, gecikmeleri ve hizmet uyarılarını sunan full-stack uygulama.

Veri kaynağı [Entur'un GTFS-Realtime akışlarıdır](https://developer.entur.no/open-data/realtime): araç konumları, sefer güncellemeleri ve hizmet uyarıları. Haritadaki araçlar Norveç'teki bütün araçlar değil, kaynağın o anda yayınladıklarıdır.

- **Backend:** ASP.NET Core 10, SignalR, EF Core, PostgreSQL / TimescaleDB, FluentValidation
- **Frontend:** Next.js 16, React 19, TypeScript, TanStack Query, Zustand, MapLibre, Tailwind CSS 4
- **Test:** xUnit, NSubstitute, Testcontainers, Vitest, React Testing Library, MSW, Playwright

<picture><source media="(prefers-color-scheme: dark)" srcset="docs/screenshots/history-and-alerts-dark.png"><img src="docs/screenshots/history-and-alerts.png" alt="Uyarılar, seçili aracın haritadaki izi ve konum geçmişi"></picture>

## Özellikler

- **Canlı harita:** Konumlar SignalR ile gelir. Bağlantı durumu üst çubukta görünür, kopan bağlantı kendiliğinden yeniden kurulur ve tam listeyle eşitlenir.
- **Arama ve filtre:** Hat numarası, güzergâh, işletme veya araç numarası tek kutudan aranır ("AtB 13" gibi; "bodo" yazınca "Bodø" bulunur). Araç türü ve hat da seçilebilir. Araçlar hatlarına göre gruplanır. Filtre URL'de tutulur, bağlantı paylaşıldığında korunur.
- **Araç ayrıntıları:** Hat, işletme, sefer, durak, doluluk, gecikme ve sıradaki en fazla beş durağın tahmini varış saati. Yayınlanmayan bilgi boş satır olarak gösterilmez.
- **Konum geçmişi:** 30 dakika, 1 saat veya 3 saat. Tablo sunucuda sayfalanır, iz haritada çizilir ve canlı konumlarla uzar.
- **Hizmet uyarıları:** O an geçerli uyarılar, etkilediği hat ve durak adlarıyla listelenir ve aranır; seçili aracı ilgilendirenler araç panelinde de görünür.
- **Sistem durumu:** Son başarılı okuma, yazılan kayıt, başarısız okuma, bağlı istemci ve çalışma süresi.
- **Koyu ve aydınlık mod:** İlk açılışta sistem ayarı kullanılır, üst çubuktan değiştirilir ve seçim hatırlanır. Bu sayfadaki görseller de GitHub temanıza göre değişir.
- **Türkçe / İngilizce** arayüz ve 375 px genişliğe kadar mobil düzen.

| Gecikme ve sıradaki duraklar | Mobil (375 px) |
|---|---|
| <picture><source media="(prefers-color-scheme: dark)" srcset="docs/screenshots/vehicle-details-dark.png"><img src="docs/screenshots/vehicle-details.png" alt="Araç ayrıntıları ve gecikme"></picture> | <picture><source media="(prefers-color-scheme: dark)" srcset="docs/screenshots/mobile-dark.png"><img src="docs/screenshots/mobile.png" alt="Mobil görünümde araç ayrıntıları" width="260"></picture> |

<details>
<summary>Diğer ekranlar</summary>

<picture><source media="(prefers-color-scheme: dark)" srcset="docs/screenshots/live-map-dark.png"><img src="docs/screenshots/live-map.png" alt="Canlı harita"></picture>
<picture><source media="(prefers-color-scheme: dark)" srcset="docs/screenshots/system-status-dark.png"><img src="docs/screenshots/system-status.png" alt="Sistem durumu"></picture>

</details>

## Çalıştırma

Docker ve Docker Compose gerekir. `.env.example` dosyasını `.env` olarak kopyalayıp `POSTGRES_PASSWORD` değerini belirleyin:

```bash
cp .env.example .env
docker compose up --build
```

| Adres | İçerik |
|---|---|
| http://localhost:3000 | Arayüz |
| http://localhost:5086/health/ready | Sağlık kontrolü |
| http://localhost:5086/swagger | API belgesi (`.env` içinde `SWAGGER_ENABLED=true` ise) |

Portlar doluysa `.env` içindeki `POSTGRES_PORT`, `BACKEND_PORT` ve `FRONTEND_PORT` değiştirilebilir. `docker compose down` veriyi korur, `docker compose down -v` siler. Parola, veritabanı ilk oluşturulurken kaydedilir; sonradan `.env` içinde değiştirmek yetmez.

## Mimari

```mermaid
flowchart LR
    Entur["Entur GTFS-RT<br/>konum, sefer, uyarı"] --> Workers["Arka plan servisleri"]
    Workers --> Changes["Doğrulama ve<br/>değişiklik algılama"]
    Changes --> Live[("Bellek<br/>güncel durum")]
    Changes --> Queue["Sınırlı kuyruk"]
    Queue --> Writer["Toplu yazma,<br/>yeniden deneme"]
    Writer --> DB[("TimescaleDB<br/>son 3 saat")]
    Live --> Hub["SignalR"]
    Live --> Api["REST API"]
    DB --> Api
    Planner["Entur Journey Planner<br/>adlar, tarife"] --> Api
    Hub --> Cache["TanStack Query<br/>önbelleği"]
    Api --> Cache
    Cache --> UI["React / MapLibre"]
```

### Backend

```
Domain          varlıklar
Application     iş kuralları, doğrulama, arayüz tanımları
Infrastructure  Entur istemcileri, veritabanı, arka plan servisleri
WebApi          controller'lar, SignalR hub'ı, hata yönetimi
```

Bağımlılıklar içe doğrudur ve bu kural `ArchitectureTests` ile denetlenir. Controller'lar yalnızca arayüzleri bilir, doğrulama FluentValidation sınıflarındadır.

### Frontend

```
src/app         sayfa ve özelliklerin birleştirildiği yer
src/features    vehicles, alerts, live-map, system-status
src/shared      API istemcisi, gerçek zamanlı bağlantı, ortak bileşenler
```

Bağımlılık yönü `app → features → shared` şeklindedir. Özellikler birbirini import edemez, dışarıya yalnızca `index.ts` ile açılır; aykırı bir import ESLint hatasıdır.

### Kararlar

- **Sunucu verisi yalnızca TanStack Query'dedir.** SignalR olayları aynı önbelleği günceller. Zustand'da sadece seçili araç ve bağlantı durumu, URL'de ise filtre durur. Böylece aynı verinin iki kopyası oluşmaz.
- **API tipleri elle yazılmaz.** `backend/openapi.json` dosyasından üretilir. Bir backend testi bu dosyanın çalışan API ile, CI ise üretilen tiplerin bu dosyayla aynı olduğunu denetler.
- **Canlı veri ile geçmiş ayrıdır.** Canlı yayın veritabanını beklemez. Veritabanı kapanırsa harita çalışmaya devam eder, kayıtlar bellekte bekler ve yeniden denenir. Kesinti yaklaşık 50 dakikayı geçerse kuyruk dolar ve en eski kayıtlar atılır: geçmişte boşluk oluşur, harita durmaz.
- **Geçmiş bir hypertable'dır.** Süresi dolan veri satır satır değil, chunk olarak silinir.
- **Yavaş istemci diğerlerini bekletmez.** Her SignalR istemcisinin kendi kuyruğu vardır; geride kalan istemciye birikmiş güncellemeler yerine güncel liste gönderilir.
- **Varış saati tahmini = tarifedeki saat + yayınlanan gecikme.** Entur sefer güncellemelerinde yalnızca gecikme bulunur. Sefer, numarasının yanında hizmet günüyle de eşleştirilir; yoksa gece yarısını geçen bir sefer ertesi günün gecikmesini gösterebilir.
- **İstekler sınırlıdır.** Her istemci adresi dakikada en fazla 300 istek yapabilir, arama terimi en fazla 100 karakterdir. Sınırsız uzunlukta bir arama sunucuyu bir saniyeden fazla meşgul edebiliyordu.
- **Aynı uyarılar birleştirilir.** Kaynak aynı metni her hat için ayrı ayrı yayınlayabiliyor.
- **Kimlik yerine ad gösterilir.** Canlı akışta hat yalnızca `ATB:Line:2_13` gibi bir kimliktir. Numarası, adı ve işletmesi Entur'un Journey Planner servisinden tek sorguda alınıp 12 saat saklanır. Yalnızca sefer kimliği taşıyan uyarıların hattı da böyle bulunur. Servis kapalıysa harita çalışmaya devam eder, hat "bilgisi yok" olarak görünür.
- **Koyu harita için ayrı bir sağlayıcı yoktur.** OpenStreetMap yalnızca açık renkli karo yayınlar; koyu modda MapLibre aynı karoların parlaklığını tersine çevirir.
- **Eski konum belli edilir.** [GTFS-Realtime önerilerine](https://gtfs.org/documentation/realtime/realtime-best-practices/) göre konum 90 saniyeden eski olmamalıdır; daha eskiyse araç panelinde uyarı çıkar.

## API

| Yöntem | Uç nokta |
|---|---|
| `GET` | `/api/vehicles/latest?route=&search=` (`route`: hat kimliği veya numarası) |
| `GET` | `/api/vehicles/{vehicleId}/history?from=&to=&page=&pageSize=` |
| `GET` | `/api/vehicles/reference?stopId=&tripId=` |
| `GET` | `/api/lines` |
| `GET` | `/api/trips/{tripId}/progress?serviceDate=` |
| `GET` | `/api/alerts` |
| `GET` | `/api/system/status` |
| `GET` | `/health/live`, `/health/ready` |
| SignalR | `/hubs/vehicles`: `ReceiveSnapshot`, `ReceiveUpdates`, `AlertsChanged` |

## Testler

| Proje | Sayı | Kapsam |
|---|---:|---|
| `Application.Tests` | 71 | İş kuralları |
| `Infrastructure.Tests` | 37 | Entur verisinin okunması, kuyruk ve arka plan servisleri |
| `WebApi.Tests` | 29 | Controller, SignalR yayını, mimari kurallar |
| `IntegrationTests` | 16 | Gerçek TimescaleDB ile API ve SignalR (Docker gerekir) |
| Vitest | 101 | Saf fonksiyonlar, MSW ile bileşenler |
| Playwright | 7 senaryo | Masaüstü ve 375 px; backend taklit edilir |

```bash
dotnet test backend/VehicleTracker.slnx

cd frontend
npm ci
npm run lint
npm run typecheck
npm test
npx playwright install chromium
npm run test:e2e
```

Backend sözleşmesi değiştiğinde `UPDATE_OPENAPI=1` ortam değişkeniyle entegrasyon testleri, ardından `npm run generate:api` çalıştırılır.

## Ölçümler

Yerel Docker ortamında alınmış tekil ölçümlerdir, performans garantisi değildir.

**Hafta içi hacim, 17 Kasım 2026 Salı, 13.00–15.00 (Türkiye saati)**

| Ölçüm | Sonuç |
|---|---:|
| Alınan kayıt | 1.062.601 |
| Saatlik ortalama | 531.301 |
| Tablo boyutu (1.441.600 kayıt, indekslerle) | 583 MB |
| Kaynaktaki gözlemden backend'e gecikme, p95 | 18,05 sn |

- Sabah yoğunluğu ölçülmedi; saatlik hacim o saatlerde daha yüksek olabilir.
- Aynı ölçümde kayıtların %83,32'sinde hız bilgisi yoktu. Arayüz bu değeri tahmin etmez, bilinmiyorsa göstermez.
- Dört saatlik ayrı bir çalışmada (14 Kasım) tablo boyutu üç saatlik saklama süresi dolunca yaklaşık 483 MB'ta sabitlendi:

![Tablo boyutunun zamana göre değişimi](docs/screenshots/hypertable-boyutu.png)

Kaynağın kendi davranışı (güncelleme sıklığı, eksik alanlar, yinelenen kayıtlar) `backend/tools/VehicleTracker.FeedProbe` ile ölçüldü: [ölçüm raporu](docs/measurements/feed-probe-2026-11-06.txt).

<details>
<summary>Dayanıklılık denemelerinin çıktıları (Kasım 2026)</summary>

**Yavaş istemci:** hızlı istemci 81 güncellemenin 81'ini aldı, yavaş istemci tek bir güncel listeyle toparlandı.

![Yavaş istemci testi](docs/screenshots/yavas-istemci-testi.png)

**Eski verinin silinmesi:** kısa saklama süresi tanımlayan `docker-compose.demo.yml` ile.

![Eski chunk'ların silinmesi](docs/screenshots/retention-oncesi-sonrasi.png)

</details>

## Sınırlar

- Yazılmayı bekleyen kayıtlar bellektedir; backend o sırada çökerse kaybolur.
- Güncel durum tek bir backend örneğinin belleğindedir. Birden fazla örnek için ortak bir depo ve SignalR backplane gerekir.
- Kimlik doğrulama yoktur: veri herkese açıktır ve uygulamada kullanıcı kavramı bulunmaz. İnternete açılacaksa HTTPS gerekir; araya bir ters vekil sunucu (reverse proxy) girerse istek sınırı için gerçek istemci adresi de iletilmelidir.
- Her istemci bütün araçları alır; hatta göre SignalR aboneliği yoktur.
- Oslo'nun işletmesi Ruter bu akışta araç konumu yayınlamıyor (Aralık 2026). Harita bu yüzden bütün ülkeyi gösteren bir görünümle açılır.
- Araç türü filtresi yalnızca arayüzdedir, API'de karşılığı yoktur.
- Uyarı metinleri kaynaktaki dilde gösterilir (çoğunlukla Norveççe), çevrilmez.

## Geliştirme notu

Bu projede kod yazımı, yeniden düzenleme, test ve dokümantasyon aşamalarında **yapay zekâ araçlarından yararlanılmıştır**.

Entur verileri [NLOD 2.0](https://data.norge.no/nlod/en/2.0) lisansıyla sunulur. Harita © [OpenStreetMap katkıda bulunanları](https://www.openstreetmap.org/copyright). Bu proje Entur'un resmî bir ürünü değildir. Kaynak kodu [MIT](LICENSE) lisanslıdır.
