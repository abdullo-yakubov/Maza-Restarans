# 🚀 MAZA PLATFORM — MASTER PROMPT FOR CLAUDE CODE
## Полная реализация ТЗ с использованием Background Agents

---

> **Как запустить:** Скопируй этот файл в корень проекта как `CLAUDE.md`,
> затем в Claude Code скажи: **"Запусти параллельные агенты и реализуй платформу Maza по CLAUDE.md"**

---

## 🎯 ЗАДАЧА

Реализовать платформу **«Maza»** — мобильно-веб-сервис поиска и бронирования заведений Таджикистана — **полностью**, до мельчайшего элемента, согласно ТЗ ниже. Использовать параллельные background agents для максимальной скорости.

**Стек:** C# / .NET 8 (Web API) · React 18 + TypeScript · PostgreSQL 16 · Redis · React Admin

---

## 🤖 ДИРЕКТИВА ДЛЯ АГЕНТОВ

При старте немедленно запусти **7 параллельных background agents** командой `/bg` или через `claude --bg`:

```
/bg "AGENT-1: Database & Migrations — реализуй всю схему БД PostgreSQL"
/bg "AGENT-2: Backend Auth & Users — реализуй аутентификацию и профили"
/bg "AGENT-3: Backend Core API — заведения, поиск, фильтры, карточка"
/bg "AGENT-4: Backend Reviews & Bookings — отзывы, бронь, банкеты, заказы"
/bg "AGENT-5: Frontend Core — React SPA, роутинг, каталог, карточка, карта"
/bg "AGENT-6: Frontend UX — отзывы, бронирование, профиль, AI-помощник"
/bg "AGENT-7: Infra & Config — Docker, CI/CD, Redis, миграции, тесты"
```

После запуска агентов — координируй их работу, отслеживай статус через `claude agents`, разрешай конфликты, интегрируй результаты.

---

## 📁 СТРУКТУРА ПРОЕКТА

```
maza/
├── CLAUDE.md                          ← этот файл
├── docker-compose.yml
├── .github/workflows/ci.yml
│
├── backend/
│   ├── Maza.sln
│   ├── src/
│   │   ├── Maza.Domain/               ← сущности, value objects, интерфейсы
│   │   ├── Maza.Application/          ← CQRS (MediatR), сервисы, DTO, валидация
│   │   ├── Maza.Infrastructure/       ← EF Core, репозитории, внешние сервисы
│   │   └── Maza.API/                  ← контроллеры, middleware, DI, Program.cs
│   └── tests/
│       ├── Maza.UnitTests/
│       └── Maza.IntegrationTests/     ← Testcontainers (PostgreSQL)
│
├── frontend/
│   ├── package.json
│   ├── vite.config.ts
│   ├── tailwind.config.ts
│   ├── src/
│   │   ├── app/                       ← store, router, providers
│   │   ├── entities/                  ← venue, review, booking, user
│   │   ├── features/                  ← поиск, фильтры, отзыв, бронь
│   │   ├── pages/                     ← все страницы по роутингу
│   │   ├── widgets/                   ← составные компоненты
│   │   ├── shared/                    ← ui-kit, хуки, утилиты, i18n
│   │   └── admin/                     ← React Admin панель
│   └── public/
│       └── manifest.json              ← PWA
│
└── database/
    ├── migrations/                    ← EF Core migrations
    └── seeds/                         ← тестовые данные
```

---

## 📋 AGENT-1: DATABASE & MIGRATIONS

**Ответственность:** Вся схема БД PostgreSQL 16

### Требования:

1. **Установить расширения:**
   ```sql
   CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
   CREATE EXTENSION IF NOT EXISTS postgis;
   CREATE EXTENSION IF NOT EXISTS pg_trgm;
   CREATE EXTENSION IF NOT EXISTS unaccent;
   ```

2. **Реализовать все таблицы** (snake_case, UUID PK где указано, аудит-поля):

   **Пользователи:** `users`, `user_auth_methods`, `roles`, `user_roles`, `user_preferences`, `refresh_tokens`

   **Гео и заведения:** `cities`, `districts`, `venue_categories`, `cuisines`, `features`, `dishes`, `venues`, `venue_cuisines`, `venue_features`, `venue_hours`, `venue_media`

   **Меню:** `menu_categories`, `menu_items`

   **Отзывы:** `reviews`, `review_media`, `review_tags`, `review_likes`, `review_replies`, `review_reports`, `dish_ratings`

   **Бронь и заказы:** `bookings`, `banquet_requests`, `orders`, `order_items`

   **Лояльность и соцфичи:** `favorites`, `visits`, `promotions`, `promo_codes`, `loyalty_accounts`, `point_transactions`, `gift_certificates`, `collections`, `collection_items`, `voting_rooms`, `voting_candidates`, `votes`, `follows`, `badges`, `user_badges`, `gastro_passport`

   **Бизнес:** `venue_staff`, `subscriptions`, `promotion_campaigns`, `payments`, `vacancies`, `venue_stats_daily`

   **Системные:** `notifications`, `push_tokens`, `translations`, `audit_log`, `moderation_queue`

3. **Индексы обязательные:**
   ```sql
   -- Гео-поиск
   CREATE INDEX idx_venues_location ON venues USING GIST(location);
   -- FTS на русском и таджикском
   CREATE INDEX idx_venues_search ON venues USING GIN(to_tsvector('russian', name || ' ' || COALESCE(description, '')));
   -- Триграммы для нечёткого поиска
   CREATE INDEX idx_venues_name_trgm ON venues USING GIN(name gin_trgm_ops);
   -- Партиционирование venue_stats_daily по дате
   -- Стандартные FK-индексы на все внешние ключи
   ```

4. **EF Core DbContext** (`MazaDbContext`) со всеми конфигурациями сущностей (Fluent API, не Data Annotations).

5. **Seed данные** для разработки:
   - 5 городов Таджикистана (Душанбе, Худжанд, Бохтар, Куляб, Хорог)
   - Все категории заведений (ресторан, чайхона, тойхона, истироҳат, кофейня, кондитерская, фастфуд)
   - Кухни (таджикская, узбекская, европейская, азиатская, фастфуд)
   - Особенности (парковка, Wi-Fi, намозхона, тапчаны, мангал, детская зона и т.д.)
   - Словарь национальных блюд (плов/оши палав, қурутоб, мастоба, самбуса, кабоб, лагман, шаурма и т.д.)
   - 20+ тестовых заведений Душанбе с координатами

---

## 📋 AGENT-2: BACKEND AUTH & USERS

**Ответственность:** Аутентификация, профили, роли, предпочтения

### Реализовать:

**Entities/Domain:**
- `User`, `UserAuthMethod`, `Role`, `UserPreference`, `RefreshToken`

**Commands/Queries (MediatR):**
```
Auth:
  RequestOtpCommand        → отправка SMS через SMS-провайдер (абстракция ISmsService)
  VerifyOtpCommand         → проверка OTP → JWT access+refresh
  OAuthLoginCommand        → Google/Apple/Telegram
  RefreshTokenCommand      → ротация refresh-токенов
  LogoutCommand            → отзыв refresh-токена

Users:
  GetCurrentUserQuery      → профиль + уровень + статус
  UpdateProfileCommand     → ник, аватар, локаль, тема
  SavePreferencesCommand   → анкета вкусов (кухни, острое, бюджет, аллергии, город)
  GetUserHistoryQuery      → визиты + отзывы
  GetGastroPassportQuery   → карта «открытых» блюд
  DeleteAccountCommand     → мягкое удаление + анонимизация данных
  ExportDataCommand        → GDPR-экспорт
```

**Endpoints:**
```
POST /api/v1/auth/otp/request     → { phone }
POST /api/v1/auth/otp/verify      → { phone, code }
POST /api/v1/auth/oauth/{provider} → { idToken }
POST /api/v1/auth/refresh         → { refreshToken }
POST /api/v1/auth/logout          → { refreshToken }
GET  /api/v1/users/me
PATCH /api/v1/users/me
PUT  /api/v1/users/me/preferences
GET  /api/v1/users/me/history
GET  /api/v1/users/me/passport
DELETE /api/v1/users/me
```

**Безопасность:**
- OTP: rate-limit 3 попытки за 10 мин, кулдаун 60 сек, блокировка после 5 неверных
- JWT: access TTL=15мин, refresh TTL=30дней с ротацией, хранение хэша в БД
- RBAC: policy-based через `IAuthorizationService` (.NET)
- Хэш OTP в Redis с TTL, не хранить в БД

**Сервисы:**
- `ISmsService` → реализация для локального SMS-провайдера (mock для dev)
- `IJwtService` → генерация/валидация токенов
- `IOAuthService` → верификация Google/Apple/Telegram токенов
- `IFileStorageService` → загрузка аватара в S3

---

## 📋 AGENT-3: BACKEND CORE API

**Ответственность:** Заведения, поиск, фильтры, карта, меню, карточка

### Реализовать:

**Поиск и каталог:**
```csharp
// Команды/запросы
SearchVenuesQuery {
    // Все фильтры из ТЗ:
    string? TextQuery,
    int[]? CategoryIds,
    int[]? CuisineIds,
    int? PriceLevelMin, int? PriceLevelMax,
    int? AvgCheckMin, int? AvgCheckMax,
    decimal? RatingMin,
    double? Lat, double? Lng, double? RadiusMeters,
    int? DistrictId, int? CityId,
    string? Purpose,            // date/family/kids/business/toy/funeral
    int[]? FeatureIds,          // parking/wifi/hookah/namozxona/tapchan...
    string? DishCode,           // osh_palav/qurutob/kabob...
    bool? IsHalal,
    bool? HasAlcohol,
    bool? OpenNow,
    bool? IsRamadanMenu,
    string Sort,                // popular/price_asc/price_desc/newest/nearest/rating
    int Page, int PageSize
}

GetVenueByIdQuery             → полная карточка
GetVenueMenuQuery             → меню с категориями и фото
GetVenueAvailabilityQuery     → слоты брони на дату
GetVenuePriceHistoryQuery     → история среднего чека
GetVenueMapPointsQuery        → точки/кластеры для карты (bbox + фильтры)
GetVenueReviewsQuery          → отзывы с фото/видео
```

**Полнотекстовый поиск:**
```sql
-- PostgreSQL FTS + триграммы
SELECT v.*,
  ts_rank(to_tsvector('russian', v.name || ' ' || v.description), plainto_tsquery('russian', @query)) AS rank,
  ST_Distance(v.location::geography, ST_MakePoint(@lng, @lat)::geography) AS distance_m
FROM venues v
WHERE (
  to_tsvector('russian', v.name || ' ' || COALESCE(v.description,'')) @@ plainto_tsquery('russian', @query)
  OR v.name ILIKE '%' || @query || '%'
  OR similarity(v.name, @query) > 0.3
)
AND v.deleted_at IS NULL
AND v.status = 'published'
ORDER BY rank DESC, distance_m ASC
```

**Гео-поиск (PostGIS):**
```sql
WHERE ST_DWithin(
  v.location::geography,
  ST_MakePoint(@lng, @lat)::geography,
  @radius_meters
)
ORDER BY ST_Distance(v.location::geography, ST_MakePoint(@lng, @lat)::geography)
```

**Кэширование (Redis):**
- Горячие выборки (топ заведения по городу) TTL=5мин
- Агрегаты рейтинга TTL=1час (инвалидируются при новом отзыве)
- Гео-запросы без текста TTL=2мин

**Endpoints:**
```
GET  /api/v1/venues                  → каталог с фильтрами
GET  /api/v1/venues/{id}             → карточка
GET  /api/v1/venues/{id}/menu        → меню
GET  /api/v1/venues/{id}/reviews     → отзывы
GET  /api/v1/venues/{id}/availability → слоты
GET  /api/v1/venues/{id}/price-history
GET  /api/v1/venues/map              → точки для карты
GET  /api/v1/collections             → подборки
GET  /api/v1/collections/{id}        → подборка
GET  /api/v1/promotions              → акции
```

**Ответ GetVenues (пример):**
```json
{
  "totalCount": 42,
  "items": [{
    "id": "uuid",
    "name": "Чойхона Рохат",
    "category": { "code": "teahouse", "nameRu": "Чайхона" },
    "cuisines": [{ "code": "tajik", "nameRu": "Таджикская" }],
    "features": ["parking", "tapchan", "namozxona"],
    "priceLevel": 2,
    "avgCheck": 90,
    "ratingOverall": 4.6,
    "ratingFood": 4.8,
    "ratingService": 4.4,
    "ratingAtmosphere": 4.7,
    "ratingPrice": 4.5,
    "ratingCleanliness": 4.6,
    "reviewsCount": 318,
    "distanceMeters": 740,
    "isHalal": true,
    "hasAlcohol": false,
    "isVerified": true,
    "coverUrl": "https://cdn.maza.tj/...",
    "openNow": true,
    "address": "ул. Рудаки 42, Душанбе",
    "city": "Душанбе"
  }]
}
```

---

## 📋 AGENT-4: BACKEND REVIEWS, BOOKINGS, LOYALTY, SOCIAL

**Ответственность:** Отзывы, бронь, банкеты, заказы, лояльность, соцфичи, ИИ-помощник

### Реализовать:

**Отзывы:**
```csharp
CreateReviewCommand {
    VenueId, Purpose,
    RatingFood, RatingService, RatingAtmosphere, RatingPrice, RatingCleanliness,
    Text, Tags[],
    Media[],          // фото/видео/голос (15 сек)
    GeoLat, GeoLng,  // для верификации визита
}

// Антифрод pipeline:
// 1. Проверить расстояние до заведения (≤100м = verified)
// 2. Проверить частоту отзывов пользователя (лимит N в сутки)
// 3. Шаблонность текста (Levenshtein / similarity)
// 4. Возраст аккаунта (новые аккаунты → pending)
// 5. Скоринг 0..1 → если < 0.5 → pending модерацию

ReplyToReviewCommand          → ответ от заведения
LikeReviewCommand
ReportReviewCommand
```

**Бронирование:**
```csharp
CreateBookingCommand {
    VenueId, Date, Time, GuestsCount, Note,
    PrepaymentAmount?          // если заведение требует предоплату
}
// Статусы: pending → confirmed → seated → completed → cancelled/no_show
// Напоминания: push/SMS за 2ч и за 30мин

CreateBanquetRequestCommand {
    VenueId, Occasion,        // toy/wedding/jubilee/poman/birthday
    GuestsCount, EventDate,
    BudgetEstimate,
    Needs: { Stage, Musicians, Tamada, Decor, Parking }
}
// BanquetCalculator: авто-расчёт бюджета (гости × avgCheck + опции)

CreateOrderCommand {
    VenueId, Type,            // delivery/pickup
    Items[],
    RecipientInfo: {          // для «доставки мигрантам»
        Name, Phone, Address, Note
    }
}
```

**Лояльность:**
```csharp
ScanQrCommand        → начисление баллов по QR чека
ScanReceiptCommand   → OCR чека → верификация → кэшбэк
RedeemPointsCommand  → списание баллов при брони
CreateGiftCertCommand → { recipientPhone, amount }
```

**Социальные фичи:**
```csharp
CreateVotingRoomCommand   → { shareCode }
VoteInRoomCommand         → { venueId, vote: true/false }
GetVotingResultQuery      → пересечение свайпов → победитель
FollowUserCommand
ToggleFavoriteCommand
MarkVisitCommand          → { venueId } + гео-верификация
```

**ИИ-помощник:**
```csharp
// POST /api/v1/assistant/suggest
AssistantSuggestCommand {
    Query,      // "хочу плов на семью с детьми бюджет 200 сомони"
    Lat, Lng,
    Budget?,
    Locale      // ru/tj/en
}
// Логика:
// 1. Отправить запрос в LLM → извлечь: cuisine, purpose, features, priceLevel, dish
// 2. Собрать SearchVenuesQuery с извлечёнными параметрами
// 3. Вернуть топ-3 заведения

AssistantSurpriseCommand → { lat, lng } → случайное заведение (взвешенно по рейтингу)
```

**Endpoints:**
```
POST   /api/v1/venues/{id}/reviews
POST   /api/v1/reviews/{id}/like
POST   /api/v1/reviews/{id}/report
POST   /api/v1/reviews/{id}/reply
POST   /api/v1/bookings
GET    /api/v1/bookings/me
POST   /api/v1/bookings/{id}/cancel
POST   /api/v1/banquets
POST   /api/v1/orders
POST   /api/v1/loyalty/scan
POST   /api/v1/gift-certificates
POST   /api/v1/voting-rooms
POST   /api/v1/voting-rooms/{code}/vote
GET    /api/v1/voting-rooms/{code}/result
POST   /api/v1/users/{id}/follow
POST/DELETE /api/v1/venues/{id}/favorite
POST   /api/v1/visits
POST   /api/v1/assistant/suggest
POST   /api/v1/assistant/surprise
```

**Фоновые задачи (Hangfire/Worker Service):**
```csharp
// Запускаются как BackgroundService:
RatingAggregatorJob      → пересчёт рейтинга заведения (очередь событий после отзыва)
BookingReminderJob       → push/SMS напоминания о броне (каждые 5 мин)
AntifraudScoringJob      → асинхронный скоринг отзывов в очереди
StatsAggregatorJob       → ежедневная агрегация venue_stats_daily (00:30)
PushNotificationJob      → батч-отправка push-уведомлений (FCM/APNs/Web Push)
PointsExpiryJob          → истечение баллов (еженедельно)
```

---

## 📋 AGENT-5: FRONTEND CORE

**Ответственность:** React SPA — роутинг, каталог, карточка, карта, поиск, фильтры

### Технологии:
```json
{
  "react": "^18.3",
  "typescript": "^5.4",
  "vite": "^5.2",
  "react-router-dom": "^6.23",
  "@reduxjs/toolkit": "^2.2",
  "tailwindcss": "^3.4",
  "maplibre-gl": "^4.3",
  "react-i18next": "^14.1",
  "react-hook-form": "^7.51",
  "zod": "^3.23",
  "supercluster": "^8.0",
  "swiper": "^11.1",
  "react-query": "^5.0"
}
```

### Страницы и компоненты:

**Главная `/`:**
```tsx
// Секции:
// 1. Hero с поиском (текст + голос)
// 2. Горизонтальная лента категорий (иконки: ресторан/чайхона/тойхона/...)
// 3. "Рекомендуем вам" (персонализированная, ≤10 карточек)
// 4. "Популярно сейчас" (по рейтингу)
// 5. "Новое в городе" (по created_at)
// 6. Подборки-карусели (Лучшие для свидания / Где вкусный плов / ...)
// 7. Сезонный блок (Рамазан/Навруз/Лето — условный рендер)
// 8. Кнопка "Удиви меня" (рандом заведение)
```

**Каталог `/search`:**
```tsx
<FilterPanel>                    // sticky сверху или sheet снизу (mobile)
  <PriceRangeSlider />           // ползунок среднего чека в сомони
  <CategoryChips />              // чипы категорий
  <CuisineMultiSelect />         // кухни
  <PurposeSelect />              // повод
  <FeatureToggleGrid />          // иконки особенностей
  <DishSearch />                 // поиск по блюду
  <SpecialToggles>               // халол / открыто / Рамазан / алкоголь
  <DistrictPicker />             // район города
</FilterPanel>

<SortDropdown />                 // популярность/цена/рейтинг/новизна/расстояние

<VenueGrid>                      // список или сетка (2 колонки mobile)
  <VenueCard
    name rating avgCheck priceLevel
    distanceMeters openNow
    coverImage cuisine features
    isHalal isVerified
  />
</VenueGrid>

<EmptyState icon="🍽️" message="Ничего не найдено — попробуй изменить фильтры" />
```

**Карточка заведения `/venue/:id`:**
```tsx
<VenueGallery photos={} videos={} />           // swiper, fullscreen
<VenueHeader name category rating reviewsCount avgCheck priceLevel />
<QuickActions>                                  // Избранное / Поделиться / Был здесь
<OpenStatus hours openNow />
<RatingBreakdown>                               // 5 критериев + общий
  food / service / atmosphere / price / cleanliness
</RatingBreakdown>
<FeatureIcons features={} />                   // иконки особенностей
<HonestyBadge score={} />                      // честность цен/порций
<MenuSection>
  <MenuCategoryTabs />
  <MenuItemCard name price photo isAvailable />
</MenuSection>
<MapEmbed location={} address={} />
<DirectionsButton />                           // deeplink навигация
<BookingButton />                              // → /venue/:id/booking
<ReviewList>
  <ReviewCard                                  // рейтинги + текст + фото + теги
    purpose rating text tags media
    verifiedVisit helpfulCount
    venueReply
  />
</ReviewList>
<SimilarVenues />                              // «похожие рядом»
```

**Карта `/map`:**
```tsx
// MapLibre GL с OpenStreetMap тайлами
// Кластеризация через supercluster
// Фильтр-панель аналогично каталогу
// Popup при клике на точку → мини-карточка → ссылка на полную
// Слои: показывать/скрывать категории (чайхона / тойхона / зоны отдыха)
// Кнопка "Где я" → geolocation
// Heatmap режим загруженности (опционально)
```

### RTK Query API слайсы:
```typescript
// src/app/api/venuesApi.ts
export const venuesApi = createApi({
  reducerPath: 'venuesApi',
  baseQuery: fetchBaseQuery({ baseUrl: '/api/v1' }),
  tagTypes: ['Venue', 'Review', 'Favorite'],
  endpoints: (builder) => ({
    searchVenues: builder.query<VenueListResponse, SearchParams>(),
    getVenue: builder.query<VenueDetail, string>(),
    getVenueMenu: builder.query<MenuResponse, string>(),
    getVenueReviews: builder.query<ReviewListResponse, ReviewParams>(),
    getMapPoints: builder.query<MapPoint[], MapParams>(),
    toggleFavorite: builder.mutation<void, string>(),
  })
});
```

### i18n (ru/tj/en):
```
public/locales/
  ru/translation.json   ← все строки на русском
  tj/translation.json   ← таджикский (кириллица)
  en/translation.json   ← английский (туристический режим)
```

Локальные термины обязательно включить: «оши палав», «тойхона», «истироҳат», «чойи кабуд», «намозхона», «сурфа», «тапчан», «қурутоб»

---

## 📋 AGENT-6: FRONTEND UX — БРОНЬ, ОТЗЫВЫ, ПРОФИЛЬ, ИИ

**Ответственность:** UX-тяжёлые фичи

### Компоненты:

**Форма отзыва:**
```tsx
<ReviewForm venueId={}>
  <StarRatingGrid criteria={[food, service, atmosphere, price, cleanliness]} />
  <PurposeSelect />                      // повод визита
  <TagCloud tags={['вкусно','дорого','долго ждали','уютно','быстро','чисто']} />
  <TextArea placeholder="Расскажи о своём визите..." maxLength={1000} />
  <MediaUpload
    accept="image/*,video/*,audio/*"
    maxFiles={10}
    voiceRecord maxDuration={15}        // голосовой отзыв 15 сек
  />
  <GeoVerificationBanner                 // «Вы рядом с заведением? Подтвердите визит»
    onVerify={requestGeolocation}
  />
</ReviewForm>
```

**Форма бронирования:**
```tsx
<BookingForm venueId={}>
  <DateTimePicker availableSlots={} />
  <GuestCountStepper min={1} max={50} />
  <NoteField />
  <PrepaymentSection amount={} methods={['alif','korti_milli']} />
</BookingForm>

<BanquetCalculator>
  <OccasionSelect options={['toy','wedding','jubilee','poman','birthday']} />
  <GuestCountInput />
  <BudgetEstimate computed={guests × avgCheck} />
  <NeedsCheckboxes options={['stage','musicians','tamada','decor','parking']} />
  <SplitBillDisplay perPerson={} total={} />
</BanquetCalculator>
```

**ИИ-помощник `/assistant`:**
```tsx
<AssistantChat>
  <AssistantHeader logo emoji="🤖" title="Куда пойти?" subtitle="Спроси — найду" />
  <ChatHistory messages={} />
  <VenueSuggestionCards count={3} />      // карточки рекомендаций
  <InputRow>
    <TextInput placeholder="Хочу плов на семью, бюджет 150 сомони..." />
    <VoiceButton onRecord={sendVoice} />   // голосовой ввод
    <SendButton />
  </InputRow>
  <QuickPrompts chips={[
    'Где поесть рядом?',
    'Куда сводить гостей?',
    'Лучшее место для тоя',
    'Бюджетно и вкусно'
  ]} />
</AssistantChat>
```

**Совместный выбор `/voting/:code`:**
```tsx
// Tinder-style свайпы по заведениям
<VotingSwiper candidates={}>
  <SwipeCard venue={} onSwipeRight={vote(true)} onSwipeLeft={vote(false)} />
</VotingSwiper>
<VotingResult                             // показывается когда все проголосовали
  winner={} matchPercent={} participants={} />
<ShareLink code={} />                     // «Пригласи друзей голосовать»
```

**Профиль `/profile`:**
```tsx
<ProfileHeader avatar level badge />
<GastroPassport>                          // карта «открытых» блюд
  <DishGrid dishes={allDishes} unlocked={userDishes} />
  <ProgressBar unlocked={12} total={30} />
</GastroPassport>
<VisitHistory visits={} />
<ReviewHistory reviews={} />
<FavoritesList venues={} offlineAvailable />
<LoyaltyCard points={} tier={} />
<BadgeCollection badges={} />
<SettingsSection locale theme notifications />
```

**PWA и оффлайн:**
```typescript
// service-worker.ts (Workbox)
// Кэшировать: избранное (IndexedDB), последние 20 просмотров, i18n файлы
// Оффлайн-баннер при потере сети
// Background sync для отложенных отзывов
```

**Lite-режим:**
```typescript
// Определять по Save-Data: true или connection.effectiveType === '2g'
// Отключить видео, загружать AVIF/WebP в 50% качества
// Skeleton screens вместо спиннеров
// Отключить анимации (prefers-reduced-motion)
```

---

## 📋 AGENT-7: INFRA, CONFIG, CI/CD, TESTS

**Ответственность:** Инфраструктура, тесты, мониторинг

### docker-compose.yml:
```yaml
services:
  postgres:
    image: postgis/postgis:16-3.4
    environment:
      POSTGRES_DB: maza
      POSTGRES_USER: maza
      POSTGRES_PASSWORD: ${POSTGRES_PASSWORD}
    volumes:
      - pgdata:/var/lib/postgresql/data
    ports: ["5432:5432"]

  redis:
    image: redis:7-alpine
    command: redis-server --appendonly yes
    volumes:
      - redisdata:/data

  backend:
    build: ./backend
    environment:
      ConnectionStrings__DefaultConnection: "Host=postgres;Database=maza;Username=maza;Password=${POSTGRES_PASSWORD}"
      Redis__ConnectionString: "redis:6379"
      Jwt__Secret: ${JWT_SECRET}
      Jwt__AccessTtlMinutes: "15"
      Jwt__RefreshTtlDays: "30"
      Sms__Provider: ${SMS_PROVIDER}
      Sms__ApiKey: ${SMS_API_KEY}
      LLM__Provider: "anthropic"
      LLM__ApiKey: ${ANTHROPIC_API_KEY}
      Storage__Provider: "s3"
      Storage__Bucket: ${S3_BUCKET}
    ports: ["5000:8080"]
    depends_on: [postgres, redis]

  frontend:
    build: ./frontend
    ports: ["3000:80"]

  nginx:
    image: nginx:alpine
    volumes:
      - ./nginx.conf:/etc/nginx/nginx.conf
    ports: ["80:80", "443:443"]
    depends_on: [backend, frontend]

  hangfire:
    build: ./backend
    entrypoint: dotnet Maza.Worker.dll    # отдельный Worker Service для фоновых задач
    depends_on: [postgres, redis]
```

### .github/workflows/ci.yml:
```yaml
# Триггеры: push main, PR
# Шаги:
# 1. Backend: dotnet build + dotnet test (Testcontainers)
# 2. Frontend: npm ci + npm run build + npm run test
# 3. Docker build (multi-stage)
# 4. Deploy на staging при merge в main
```

### Тесты:

**Backend Integration Tests (Testcontainers):**
```csharp
// Тестировать все критичные сценарии:
AuthTests: OTP flow, JWT refresh, OAuth
VenueSearchTests: фильтры, FTS, гео-поиск
ReviewTests: создание, антифрод, агрегация рейтинга
BookingTests: создание, статусы, отмена, возврат предоплаты
LoyaltyTests: начисление, списание баллов
```

**Frontend Tests:**
```typescript
// Vitest + Testing Library
VenueCard.test.tsx
FilterPanel.test.tsx
ReviewForm.test.tsx
BookingForm.test.tsx
// e2e Playwright:
search.e2e.ts      // поиск + фильтры
booking.e2e.ts     // полный flow брони
```

### Наблюдаемость:
```csharp
// Serilog → структурные логи с correlationId
// Prometheus метрики → /metrics endpoint
// Health checks → /health (PostgreSQL, Redis, SMS-провайдер)
// OpenTelemetry трассировка запросов
```

---

## ⚙️ ОБЩИЕ ПРАВИЛА ДЛЯ ВСЕХ АГЕНТОВ

### Соглашения кода:
```
Backend (C#):
- Clean Architecture: Domain → Application → Infrastructure → API
- CQRS через MediatR
- Fluent Validation для всех команд
- EF Core + No-tracking для запросов (AsNoTracking())
- ProblemDetails для всех ошибок (RFC 7807)
- XML-комментарии на всех публичных API
- Nullable reference types включены

Frontend (React/TS):
- Строгий TypeScript (strict: true)
- Feature-Sliced Design (FSD) структура
- Tailwind только с дизайн-токенами (не произвольные значения)
- Все компоненты — functional + hooks
- Мемоизация (useMemo/useCallback) для тяжёлых вычислений
- Lazy-loading всех страниц (React.lazy + Suspense)
- Обязательные типы для всех API-ответов
```

### Что НЕ пропускать (приоритет ТЗ):
1. ✅ Таджикские категории: **тойхона**, **чайхона**, **истироҳат** — обязательно отдельные типы, иконки, фильтры
2. ✅ **Намозхона**, **тапчаны/сурфа**, **халол-метка** — в features
3. ✅ **Режим Рамазан** — фильтр + сезонный блок на главной
4. ✅ **Мультиязычность** RU/TJ/EN — все строки через i18n, без хардкода
5. ✅ **Гео-верификация** отзывов — обязательная проверка расстояния
6. ✅ **Антифрод-скоринг** отзывов — не пропускать
7. ✅ **Доставка мигрантам** — поле recipientInfo в заказе
8. ✅ **ИИ-помощник** — LLM + выборка из каталога (не генерировать «из воздуха»)
9. ✅ **Совместный выбор** (голосование свайпами) — отдельная страница
10. ✅ **Гастро-паспорт** — карта «открытых» блюд в профиле
11. ✅ **Lite-режим** — экономия трафика при 2G/Save-Data
12. ✅ **Тёмная тема** — CSS-переменные, сохранение в профиле

---

## 🏁 ФИНАЛЬНЫЙ ЧЕКЛИСТ (агент-оркестратор проверяет)

После завершения всех агентов выполни проверку:

```bash
# Backend
cd backend
dotnet build --no-restore            # 0 ошибок
dotnet test                          # все тесты зелёные

# Frontend
cd frontend
npm run build                        # 0 ошибок TypeScript
npm test                             # тесты

# Docker
docker-compose up --build            # поднимается без ошибок
curl http://localhost:5000/health    # {"status":"Healthy"}
curl "http://localhost:5000/api/v1/venues?city=1&page=1&pageSize=10"
# → 200 OK с данными из seed

# Финально
open http://localhost:3000           # фронт открывается
# → Главная страница с заведениями, фильтры работают, карта отображается
```

**Проект готов когда:**
- [ ] Все API endpoints из ТЗ реализованы и возвращают правильные данные
- [ ] Frontend отображает каталог, карточку, карту, форму отзыва, бронь
- [ ] Авторизация по OTP + JWT работает
- [ ] Фильтры (включая тойхона/чайхона/халол/намозхона) работают
- [ ] i18n RU/TJ/EN переключается
- [ ] Тёмная тема переключается
- [ ] Docker Compose поднимает весь стек
- [ ] Тесты проходят

---

## 📌 ДОПОЛНИТЕЛЬНЫЕ ЗАДАЧИ (точечные доработки)

```
/bg "i18n: добавь tj и en локали в i18n.ts — скопируй все ключи из ru, переведи tj (таджикский кириллица: тойхона, истироҳат, намозхона, оши палав и т.д.), en (туристический режим). Не пропусти ни одного ключа."

/bg "PWA: создай manifest.json (name=Maza, short_name=Maza, theme_color, icons 192/512), подключи service worker через Workbox — кэшируй избранное в IndexedDB, последние 20 просмотров, i18n файлы. Добавь оффлайн-баннер компонент."

/bg "Ramadan filter: добавь isRamadanMenu: boolean в VenueListFilter и VenueMapFilter, пробрось в API query параметром, на бэке join с venue_hours WHERE is_ramadan=true, на главной покажи сезонный блок условно если текущий месяц — рамадан."
```

*Платформа Maza — единый национальный гастро-сервис Таджикистана 🇹🇯*
