# Maza — платформа поиска заведений

Монорепозиторий: backend (.NET Web API, Clean Architecture), frontend (React + Vite + TS), инфраструктура (docker-compose).

> Отклонение от ТЗ: на машине разработки доступен только .NET 10 SDK (net8.0 targeting pack недоступен), поэтому backend нацелен на **net10.0** вместо net8.0. Поведение и архитектура (Clean Architecture, EF Core, PostgreSQL+PostGIS, Serilog, FluentValidation, JWT) соответствуют ТЗ.

## Структура

```
/backend   .NET solution: Maza.Domain / Maza.Application / Maza.Infrastructure / Maza.Api
/frontend  React 18 + TypeScript + Vite, Tailwind CSS, RTK Query, react-i18next
/infra     docker-compose.yml (PostgreSQL+PostGIS, Redis), .env.example
/docs      ТЗ и сопутствующая документация
```

## Запуск

### Вариант A — всё в Docker (postgres + redis + backend + frontend)

```bash
cd infra
cp .env.example .env   # при необходимости поправить пароли/порты/OpenAi__ApiKey
docker compose up -d --build
```

Поднимает 4 контейнера:
- `maza-postgres` — PostGIS-образ Postgres 16, порт `5433` на хосте
- `maza-redis` — Redis 7, порт `6379`
- `maza-backend` — собранный из `backend/Dockerfile`, слушает `8080` в контейнере → `5080` на хосте (`BACKEND_PORT`). В `Development` (по умолчанию для локального docker-compose) при старте сам прогоняет EF Core миграции и сидинг.
- `maza-frontend` — `frontend/Dockerfile` (multi-stage: `npm run build` → статика отдаётся `nginx`), порт `80` в контейнере → `8081` на хосте (`FRONTEND_PORT`). `nginx.conf` реверс-проксирует `/api/` и `/uploads/` на `backend:8080`, поэтому фронтенд всегда обращается к API как same-origin — собирается с `VITE_API_BASE_URL=""`, без привязки к конкретному хосту/порту.

Открыть: `http://localhost:8081`. Backend напрямую (Swagger/health): `http://localhost:5080/swagger`, `http://localhost:5080/health`.

Только пересобрать после изменений в коде: `docker compose up -d --build backend frontend`.

### Вариант B — инфраструктура в Docker, backend/frontend локально (быстрее для разработки)

#### 1. Инфраструктура (PostgreSQL + Redis)

```bash
cd infra
cp .env.example .env   # при необходимости поправить пароли/порты
docker compose up -d postgres redis
```

Поднимает:
- `maza-postgres` — PostGIS-образ Postgres 16, порт `5433` на хосте (5432 занят локальным нативным Postgres-сервисом на этой машине — порт перенесён, чтобы избежать конфликта)
- `maza-redis` — Redis 7, порт `6379`

#### 2. Backend (.NET API)

```bash
cd backend
dotnet restore
dotnet run --project src/Maza.Api
```

Реальная строка подключения для локальной разработки задаётся в `backend/src/Maza.Api/appsettings.Development.json` (в `.gitignore`, не коммитится). По умолчанию слушает `http://localhost:5080` (или порт из `ASPNETCORE_URLS`).

Проверка: `GET http://localhost:5080/health` → `200 OK`.
Swagger UI: `http://localhost:5080/swagger` (только в Development).

#### 3. Frontend (Vite + React)

```bash
cd frontend
cp .env.example .env   # VITE_API_BASE_URL
npm install
npm run dev
```

По умолчанию Vite поднимается на `http://localhost:5173` (если порт занят — берёт следующий свободный).

## Стек

- **Backend:** .NET (Clean Architecture: Domain/Application/Infrastructure/Api), EF Core, Npgsql + PostGIS (NetTopologySuite), Serilog, FluentValidation, JWT Bearer, Swagger.
- **Frontend:** React 18, TypeScript, Vite, React Router v6, Redux Toolkit + RTK Query, Tailwind CSS v4, react-i18next (ru/tj/en).
- **БД:** PostgreSQL 16 + PostGIS, миграции через EF Core. Redis для кэша.

## Порты по умолчанию

| Сервис      | Порт |
|-------------|------|
| PostgreSQL  | 5433 (host) — занят нативным локальным Postgres на 5432 |
| Redis       | 6379 |
| Backend API | 5080 (локально через `dotnet run`, либо контейнер `maza-backend`) |
| Frontend    | 5173 (`npm run dev`) / 8081 (контейнер `maza-frontend`, nginx) |

## Каталог и поиск заведений (Фаза 3)

- **`GET /api/v1/venues`** — список с фильтрами/сортировками/пагинацией. **`cuisine`** (несколько значений) — заведение должно иметь **ЛЮБУЮ** из указанных кухонь (OR). **`features`** (несколько значений) — заведение должно иметь **ВСЕ** указанные особенности (AND).
- **`purpose`** — в схеме БД это поле есть только у отзывов (`reviews.purpose`), не у `venues`. Фильтр `purpose` на `/venues` и `/venues/map` подбирает заведения, у которых есть хотя бы один опубликованный отзыв с этим поводом.
- **`openNow`** считается по фиксированному смещению UTC+5 (Душанбе не использует DST с 1992 года) — без зависимости от `TimeZoneInfo`/tzdata операционной системы.
- **`sort=distance`** требует `lat`/`lng`; геозапросы (`lat`/`lng` присутствуют) никогда не кэшируются в Redis (кардинальность координат неограничена) — кэшируются только обычные списковые запросы (TTL 90с) и карточка заведения (TTL 300с, инвалидация — TTL-only заглушка).
- **`GET /api/v1/venues/map`** возвращает до 500 точек по bbox без кластеризации на backend — **кластеризация выполняется на клиенте** (frontend), т.к. на MVP-объёме данных (десятки/сотни заведений) это достаточно и не требует доп. инфраструктуры.
- PostGIS-нюанс: `ST_X`/`ST_Y` не существуют для типа `geography` (только для `geometry`), поэтому bbox-фильтр на `/venues/map` реализован через `ST_Intersects` с прямоугольным полигоном, а долгота/широта в ответах извлекаются на клиенте .NET после материализации `Point`, а не в SQL-проекции.

## Отзывы, медиа, избранное, визиты (Фаза 4)

- **Хранилище медиа:** `LocalFileStorage` — файлы пишутся в `backend/src/Maza.Api/uploads/` (раздаётся статикой по `/uploads`, в `.gitignore`). Интерфейс `IFileStorage` абстрагирует хранилище, поэтому переход на S3/MinIO в будущем не потребует переписывать логику отзывов/медиа. Превью (320×320, `SixLabors.ImageSharp` v3.x — v4 требует платной лицензии, поэтому зафиксирована свободная v3) генерируются только для фото.
- **Двухфазная загрузка медиа:** `POST /api/v1/media` создаёт независимую запись `MediaAsset` (не привязанную к отзыву) и возвращает `mediaId`; при создании отзыва `mediaIds[]` валидируются (принадлежат текущему пользователю, не использованы ранее) и переносятся в `review_media`, после чего актив помечается `consumed`. Повторное использование одного `mediaId` в другом отзыве отклоняется (`review.invalid_media`).
- **Гео-верификация визита:** порог по умолчанию **300 м** (`Reviews:GeoVerificationRadiusMeters` в конфиге), считается через `ST_DWithin` на `geography`. Альтернатива — подтверждённый `visit` (таблица `visits`, `verified=true`) за последние `Reviews:RecentVisitWindowDays` (по умолчанию 30) дней. Геолокация браузера может быть подделана, поэтому `visitVerified` — это сигнал, а не абсолютное доказательство; на это и рассчитан антифрод-скоринг и модерация.
- **Антифрод-скоринг (0..1, эвристика):** +0.3 если нет гео-подтверждения, +0.3 если аккаунт младше 3 дней, +0.2 если у пользователя уже есть отзыв за последние 10 минут (всплеск), +0.1 если текст пустой/короче 5 символов. При сумме ≥ `Reviews:AntifraudPendingThreshold` (по умолчанию **0.6**) отзыв уходит в `status=pending` + запись в `moderation_queue`; иначе — `published`.
- **Один published-отзыв на заведение:** ограничение проверяется только по `status='published'` (буквально по ТЗ) — несколько `pending`-отзывов от одного пользователя на одно заведение технически возможны одновременно (например, при повторных попытках, пока первый ждёт модерации); это сознательный, а не упущенный момент.
- **Асинхронный пересчёт рейтинга:** `System.Threading.Channels` (`ChannelRatingRecalcQueue`, unbounded) + `BackgroundService` (`RatingRecalcBackgroundService`), а не Hangfire — для локальной разработки не требуется доп. инфраструктура. Компромисс: при перезапуске процесса невыполненные задачи из очереди теряются (in-memory), но пересчёт рейтинга идempotent и дёшев, поэтому это не проблема корректности. Вес отзыва с `visitVerified=true` — **1.0**, без подтверждения — **0.5** (мягкий сигнал, а не отбрасывание). После пересчёта инвалидируется кэш `venues:detail:{id}` в Redis.
- **IDOR-защита `reply`:** ответить на отзыв может только пользователь, у которого `venues.owner_id == userId` для заведения этого отзыва (плюс политика ролей `VenueManager`); попытка ответить на отзыв чужого заведения — 403.

## Кабинет заведения и админ-панель (Фаза 5)

- **Manage API** (`/api/v1/manage/*`, роль VenueManager): профиль/меню/медиа/часы заведения, ответы на отзывы, статистика, вакансии, каркас монетизации (`subscription`, `campaigns` — create/list/cancel, без оплаты). IDOR-защита на каждом эндпоинте: `ManageService.EnsureOwnsVenueAsync` проверяет привязку пользователя к заведению через `venue_staff`/`owner_id`, а не доверяет `venueId` из запроса.
- **Admin API** (`/api/v1/admin/*`, роли Moderator/ContentManager/Admin/SuperAdmin): пользователи, верификация заведений, очередь модерации, справочники (cuisines/features/dishes/categories/cities/districts на 3 языках), подборки, баннеры, общая статистика. Пагинация — единый формат `PagedResult<T>` (`total`, `page`, `pageSize`, `items`).
- **Audit log** — критичные действия (verify/unverify, смена роли, блокировка, assign-manager, moderation decide) пишутся в `audit_log` (`AdminService.WriteAuditLogAsync`).
- **Учёт событий** — `POST /api/v1/events` (view/call/route/click) буферизуется в памяти и сбрасывается в `venue_stats_daily` раз в 30 секунд фоновым сервисом (`EventFlushBackgroundService`), чтобы не нагружать публичные запросы.
- **Frontend:** `/manage` — кабинет заведения внутри основного SPA (выбор заведения → дашборд/профиль/меню/медиа/часы/отзывы/вакансии/продвижение), доступен ролям VenueManager/Admin/SuperAdmin. `/admin` — административный раздел в том же SPA (не отдельное React Admin-приложение — решение зафиксировано ради экономии времени и бандла) с вкладками Users/Venues/Moderation/Dictionaries/Collections/Banners/Stats, доступен ролям Moderator/ContentManager/Admin/SuperAdmin. Guard (`RequireRole`) декодирует роли из JWT на клиенте (backend не отдаёт роли отдельным полем в `/users/me`) и редиректит при нехватке прав; реальная авторизация всё равно проверяется backend-политиками на каждый запрос.
- **Известное ограничение:** фронтенд-guard грубый (на уровне `/admin/*` целиком, не по вкладкам) — детальное разграничение видимости по ролям (например, Moderator не должен видеть Users) пока не реализовано на UI, хотя backend это уже разграничивает через политики.

## Финал MVP: i18n, тема, lite/PWA (Фаза 6)

- **Локализация** — react-i18next (ru/tj/en). Стартовая локаль: `localStorage('maza-locale')` → `Accept-Language` браузера → `ru`; при смене в профиле сохраняется в localStorage и используется как заголовок `Accept-Language` для всех запросов к API. Backend локализует сообщения ProblemDetails на 3 языка (`Maza.Api/Infrastructure/ErrorLocalization.cs`) по этому заголовку; код ошибки без перевода — fallback на исходное сообщение.
- **Тёмная тема** — CSS-переменные (`--color-bg`, `--color-surface`, …) + кастомный dark-вариант Tailwind v4 (`@custom-variant dark`). Анти-FOUC инлайн-скрипт в `index.html` ставит класс `dark` до рендера React. `ThemeToggle` циклит light → dark → system, синхронизация с `prefers-color-scheme`.
- **Мобильный адаптив** — нижняя таб-навигация (Поиск/Карта/Избранное/Профиль), скрыта на `/auth` и `/onboarding`.
- **Lite-режим** — `useLiteMode()` проверяет `navigator.connection.saveData`/`effectiveType`; в lite-режиме `VenueCard` и `VenuePage` не грузят обложки/галерею (плейсхолдер вместо `<img>`).
- **Code-splitting** — все страницы кроме `HomePage` — `React.lazy`; `MapPage` (maplibre-gl, ~1MB) — отдельный чанк, не грузится до перехода на `/map`.
- **PWA** — `vite-plugin-pwa`. Каталог и избранное кэшируются как `StaleWhileRevalidate` (доступны офлайн), прочие GET — `NetworkFirst`, мутации не кэшируются. `OfflineBanner` показывает баннер при потере сети. Иконка манифеста — временный SVG, набор PNG/maskable-иконок не подготовлен.
- **Обработка ошибок** — глобальный `ErrorBoundary` + страница 404 на фронте.
- **Известные ограничения:** тёмная тема применена как инфраструктура и на референсных экранах (Profile), не на 100% экранов визуально; форматирование чисел/дат по Intl и plural-формы i18next пока не подключены.

Подробнее об архитектурных решениях — `docs/ARCHITECTURE.md`. История изменений — `docs/CHANGELOG.md`.

## Тесты

- **Backend** (`backend/tests/Maza.Tests`) — интеграционные тесты на xUnit + Testcontainers (реальный `postgis/postgis:16-3.4` и `redis:7-alpine`, а не in-memory провайдер — чтобы PostGIS-специфичный код и реальные FK-констрейнты были покрыты). `MazaApiFactory` поднимает контейнеры, прогоняет миграции и сидинг через стандартный `Program.cs` (environment forced to `Development`), и умеет минтить JWT с произвольными ролями напрямую через `ITokenService` (минуя OTP-флоу) для авторизованных запросов в тестах.
  Покрыто: IDOR в `/manage/*` (менеджер A не видит заведение B), `verify` доступен только Admin, `approve` в модерации публикует отзыв и пишет `audit_log`, `POST /api/v1/events` инкрементит буферизованный счётчик статистики, OTP-флоу целиком (`request` → реальный код из Redis → `verify`), создание/лайк/репорт отзыва, бронирование (доступность слотов по часам заведения, отклонение времени вне графика, отмена с переходом статуса), фильтр модерации по статусу, аналитика (`POST /api/v1/analytics/events` кладёт событие в очередь, фаннел в `/api/v1/admin/analytics/funnel` считает шаги по сессиям).
  Запуск: `cd backend && dotnet test tests/Maza.Tests/Maza.Tests.csproj` (требует локально запущенный Docker).
- **Frontend** (`frontend/e2e`) — Playwright smoke-тесты: главная страница грузится, неизвестный маршрут → 404, неавторизованный пользователь не попадает в `/manage` и `/admin` (редирект на `/auth`), нижняя навигация скрыта на экране авторизации.
  Запуск: `cd frontend && npm run test:e2e` (поднимает свой dev-сервер автоматически, backend не требуется — тесты не делают сетевых вызовов, зависящих от его доступности).
- **Известное ограничение:** нет сквозного e2e-теста полного флоу (регистрация → поиск → отзыв → избранное → менеджер/админ-действия) — он требует поднятого backend с детерминированным OTP в e2e-окружении; сейчас покрыты только guard-ы и базовая навигация.

## CI

`.github/workflows/ci.yml` — собирает backend (`dotnet build`) и frontend (`npm ci && npm run build`) на каждый push/PR.

## Полный инвентарь проекта

Сверка с `docs/TZ_Maza_FoodDiscovery.md` показала, что backend и frontend покрывают ТЗ почти полностью (MVP + большая часть этапов 2–3). Ниже — фактический список того, что есть в коде на данный момент.

### Таблицы БД (PostgreSQL, EF Core `DbSet`)

Пользователи/доступ: `User`, `UserAuthMethod`, `Role`, `UserRole`, `UserPreferences`, `RefreshToken`.
Геосправочники/заведения: `City`, `District`, `VenueCategory`, `Cuisine`, `Feature`, `Dish`, `Venue`, `VenueCuisine`, `VenueFeature`, `VenueHours`, `VenueMedia`, `VenuePriceHistory`.
Меню: `MenuCategory`, `MenuItem`.
Отзывы: `Review`, `ReviewMedia`, `ReviewTag`, `ReviewLike`, `ReviewReply`, `ReviewReport`, `DishRating`.
Бронь/банкеты/заказы: `Booking`, `AvailabilityBlock`, `BanquetRequest`, `Order`, `OrderItem`, `Payment`.
Лояльность/акции/соц.: `Favorite`, `Visit`, `Promotion`, `PromoCode`, `LoyaltyAccount`, `PointTransaction`, `GiftCertificate`, `Collection`, `CollectionItem`, `VotingRoom`, `VotingCandidate`, `Vote`, `Follow`, `Badge`, `UserBadge`, `GastroPassportEntry`.
Бизнес-кабинет/биллинг: `Subscription`, `PromotionCampaign`, `Vacancy`, `VenueStatsDaily`.
Системные: `MediaAsset`, `AnalyticsEvent`, `Translation`, `AuditLog`, `ModerationQueue`, `Banner`, `FeatureFlag`, `ExpertVerificationRequest`.

### API-эндпоинты (`/api/v1/...`, см. контроллеры в `backend/src/Maza.Api/Controllers`)

- **Auth** — `AuthController`: OTP request/verify, OAuth `{provider}`, refresh, logout.
- **Пользователь** — `UsersController`: preferences (GET/PUT), expert-verification, гастро-паспорт; `FavoritesController`; `VisitsController`; `FollowsController`.
- **Геосправочники** — `GeoController`: `GET /api/v1/cities`, `GET /api/v1/districts?cityId=` (публичные, без авторизации).
- **Заведения/поиск** — `VenuesController`: список (включая фильтры `district`/`hasAlcohol`), карта, карточка, меню, отзывы заведения, история цен (реальные точки из `VenuePriceHistory`).
- **Отзывы** — `ReviewsController`: создание/правка/удаление, лайк, репорт, ответ заведения, `GET /api/v1/users/me/reviews` (мои отзывы); `DishRatingsController` — рейтинг блюда.
- **Бронь/банкеты/заказы** — `BookingsController`: бронь столика+отмена, доступность слотов, банкеты, заказы (доставка/самовывоз/предзаказ).
- **Лояльность/подарки/акции** — `LoyaltyController`, `GiftCertificatesController`, `PromotionsController`.
- **Подборки/голосование** — `CollectionsController`, `VotingController`.
- **ИИ-помощник** — `AssistantController` (suggest/surprise — реальный LLM-NLU слой над каталогом), `AiController` (chat).
- **Кабинет заведения** (`/manage/*`) — `ManageController`: профиль, меню, часы, медиа, отзывы/ответы, статистика, вакансии, подписка/кампании продвижения, бронь/банкеты заведения, акции.
- **Админка** (`/admin/*`) — пользователи, заведения (verify/unverify/assign-manager), модерация (очередь+жалобы), отзывы, справочники, подборки, баннеры, фиче-флаги, переводы, биллинг (подписки/кампании), верификация экспертов, аудит-лог, статистика/аналитика (overview + funnel).
- **Системные** — `EventsController`/`AnalyticsController` (трекинг событий), `MediaController` (двухфазная загрузка медиа), `FeatureFlagsController` (публичный список флагов), `HealthController`.

### Страницы frontend (`frontend/src/pages`)

Публичные: `HomePage` (лента: популярное/новое/подборки/ИИ-CTA/«Удиви меня»), `SearchPage`, `MapPage`, `VenuePage`, `BookingPage`, `AssistantPage` (ИИ-чат), `CollectionsListPage`, `CollectionPage`, `VotingRoomPage`, `CreateVotingRoomPage`, `AuthPage`, `OnboardingPage`, `NotFoundPage`.
Пользователь: `ProfilePage`, `FavoritesPage`, `LoyaltyPage`, `GiftCertificatesPage`.
Кабинет заведения (`/manage/*`): `ManagePickerPage`, `ManageLayout`, `ManageDashboardPage`, `ManageProfilePage`, `ManageMenuPage`, `ManageMediaPage`, `ManageHoursPage`, `ManageReviewsPage`, `ManageVacanciesPage`, `ManagePromotionPage`, `ManageBookingsPage`, `ManageBanquetsPage`.
Админка (`/admin/*`): `AdminLayout`, `AdminUsersPage`, `AdminVenuesPage`, `AdminModerationPage`, `AdminReviewsPage`, `AdminDictionariesPage`, `AdminCollectionsPage`, `AdminBannersPage`, `AdminStatsPage`, `AdminAnalyticsPage`, `AdminBillingPage`, `AdminExpertVerificationsPage`, `AdminTranslationsPage`, `AdminFeatureFlagsPage`, `AdminAuditLogPage`.

### Известные ограничения / вне MVP

- **Telegram OAuth и Telegram-бот** — не реализованы (опциональный канал по ТЗ, раздел 9.4/12, вне MVP).
- Загруженность заведения в реальном времени и полноценная история среднего чека (этап 3 ТЗ) — частично (price-history эндпоинт есть, real-time occupancy — нет).
- Внешние интеграции (реальный SMS-провайдер РТ, платёжные шлюзы Алиф/Корти Милли/ДС/Эсхата, LLM-провайдер) — в dev-режиме используются заглушки/локальные провайдеры; перед продом требуют подключения реальных ключей и вебхуков.

### Исправлено в ходе финальной проверки (2026-06-24)

- **Главная страница (`/`)** ранее рендерила только ИИ-чат вместо ленты/каталога, требуемых ТЗ (3.7, 6.2). Теперь `/` — настоящая лента (популярное, новое в городе, подборки, CTA на ассистента, «Удиви меня»), а ИИ-чат — на своей странице `/assistant`.
- **ИИ-чат** ранее работал на полностью клиентском моке (`mockVenues.ts`, фейковая задержка) и никогда не обращался к backend. Теперь `aiChatApi` вызывает реальные `/api/v1/assistant/suggest` и `/api/v1/assistant/surprise`.
- **Фильтр по району и алкоголю** (ТЗ 3.2) — backend уже поддерживал `district`/`hasAlcohol`, но фронтенд их не выводил (`hasAlcohol` был хардкожен как `undefined`). Добавлен публичный справочник `GET /api/v1/cities`, `GET /api/v1/districts?cityId=` (новый `GeoController`/`IGeoDictionaryRepository`) и оба фильтра показаны в `FilterPanel`.
- **История визитов/отзывов и гастро-паспорт в профиле** (ТЗ 3.1, 5.2) — backend не отдавал список своих отзывов отдельным эндпоинтом; добавлен `GET /api/v1/users/me/reviews` (`ReviewRepository.GetMyReviewsAsync`). `ProfilePage` теперь показывает «Был здесь» (визиты), «Мои отзывы» и гастро-паспорт (бейджи + открытые блюда из уже существующего `/users/me/passport`).
- **История цен на карточке заведения** (ТЗ 3.3) — раньше `/price-history` возвращал одну фейковую точку (текущий чек). Добавлена таблица `venue_price_history` + фоновый сервис `VenuePriceHistoryBackgroundService` (ежедневный снапшот `avg_check` для опубликованных заведений, плюс снапшот сразу при старте), эндпоинт переписан на реальные точки, на фронтенде — мини-график (`PriceHistoryChart`, SVG-полилиния без новых зависимостей).
- **Калькулятор «разделить счёт»** (ТЗ 3.8, 6.3) — отсутствовал; добавлен `SplitBillCalculator` (сумма + кол-во человек + чаевые) на карточке заведения.
- **Город по умолчанию в анкете вкусов** (ТЗ 3.1) — `OnboardingPage` не собирал этот параметр; добавлен выбор города (через новый `/api/v1/cities`) с сохранением в `defaultCityId` через `PATCH /users/me`.
- **Известное ограничение:** в сид-данных нет заведений с заполненным `district_id`/`has_alcohol=true`, поэтому фильтр по району/алкоголю и привязка к городу в онбординге сейчас не на чём продемонстрировать визуально без правки сидера — сама функциональность end-to-end рабочая (проверено напрямую через API).
