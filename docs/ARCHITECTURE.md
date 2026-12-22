# Архитектура Maza

## Backend: Clean Architecture

```
Maza.Domain          — сущности и доменная логика, без зависимостей от EF Core/ASP.NET
Maza.Application     — сервисы, DTO, интерфейсы репозиториев (порты), исключения
Maza.Infrastructure   — EF Core (PostgreSQL+PostGIS), реализации репозиториев, Redis, файловое хранилище
Maza.Api             — контроллеры, middleware, DI-композиция, Swagger
```

Зависимости идут только внутрь: `Api → Infrastructure → Application → Domain`. `Application` не знает о EF Core — общается с данными через интерфейсы (`IManageRepository`, `IAdminRepository`, и т.д.), которые реализует `Infrastructure`.

## Поток данных (пример: создание отзыва)

1. `ReviewsController` принимает запрос, достаёт `userId` из JWT.
2. `ReviewService` (Application) проверяет бизнес-правила: не оставлял ли уже отзыв, не менеджер ли заведения, гео-верификация визита (`ST_DWithin` через `IReviewRepository`).
3. Антифрод-скоринг — эвристика в `ReviewService`; при превышении порога отзыв уходит в `status=pending` + запись в `moderation_queue`.
4. Пересчёт рейтинга — асинхронно через `ChannelRatingRecalcQueue` + `RatingRecalcBackgroundService`, чтобы не блокировать ответ API.
5. После пересчёта инвалидируется кэш `venues:detail:{id}` в Redis.

## Ключевые решения

- **Гео-верификация** — `ST_DWithin` на `geography`, порог по умолчанию 300 м (`Reviews:GeoVerificationRadiusMeters`). Геолокация браузера может быть подделана — это сигнал, не доказательство; на это рассчитан антифрод-скоринг.
- **Асинхронный пересчёт рейтинга** — `System.Threading.Channels`, не Hangfire/очередь во внешней инфраструктуре. Компромисс: задачи из очереди теряются при перезапуске процесса (in-memory), но пересчёт идемпотентен.
- **IDOR-политики в кабинете заведения** — каждый `/manage/*`-эндпоинт проверяет `venue_staff`/`owner_id` через `ManageService.EnsureOwnsVenueAsync`, а не доверяет `venueId` из запроса. Чужое заведение → 403.
- **Audit log** — критичные admin-действия (verify, смена роли, блокировка, moderation decide) пишутся в `audit_log` (`AdminService.WriteAuditLogAsync`).
- **Учёт событий статистики** — `POST /api/v1/events` буферизуется в памяти (`BufferedEventTracker`) и сбрасывается в `venue_stats_daily` раз в 30 секунд фоновым сервисом (`EventFlushBackgroundService`), чтобы не нагружать публичные запросы синхронной записью в БД.
- **Кэш Redis** — обычные списковые запросы каталога (TTL 90с) и карточка заведения (TTL 300с); геозапросы (`lat`/`lng`) никогда не кэшируются — кардинальность координат неограничена.
- **Локализация ошибок** — `ErrorLocalization` маппит коды ошибок (`auth.otp.invalid_code`, `review.forbidden`, и т.д.) на RU/TJ/EN тексты по заголовку `Accept-Language`; неизвестные коды возвращают исходное (английское) сообщение.

## Frontend

```
src/app          — store, i18n-инфраструктура не входящая в i18n.ts, тема, BottomNav, ErrorBoundary
src/api           — baseApi (RTK Query, refresh-on-401)
src/features/*    — модули по бизнес-доменам (auth, catalog, favorites, bookings, reviews)
src/pages         — страницы-маршруты, лениво загружаются (React.lazy) кроме HomePage
```

- **Тема** — CSS-переменные (`--color-bg`, `--color-surface`, …) + Tailwind v4 custom dark-variant (`@custom-variant dark`). Анти-FOUC скрипт в `index.html` ставит класс `dark` до рендера React, читая `localStorage('maza-theme')`/`prefers-color-scheme`.
- **i18n** — react-i18next, ru/tj/en, локаль выбирается: сохранённая в localStorage → Accept-Language браузера → ru. При сохранении профиля locale пишется в `localStorage('maza-locale')` и попадает в заголовок `Accept-Language` всех запросов к API.
- **Code-splitting** — все страницы кроме `HomePage` загружаются через `React.lazy`; `MapPage` (maplibre-gl, ~1MB) — отдельный чанк, не грузится до перехода на `/map`.
- **PWA** — `vite-plugin-pwa`, `generateSW`. Каталог/карточки заведений — `StaleWhileRevalidate`, избранное — тоже SWR (доступно офлайн из кэша), любые другие GET — `NetworkFirst`, мутации не кэшируются.
- **Lite-режим** — `useLiteMode()` проверяет `navigator.connection.saveData`/`effectiveType`; в lite-режиме `VenueCard` не грузит обложку (плейсхолдер), `VenuePage` скрывает полосу миниатюр галереи.

## Известные ограничения MVP

- Платежи (Алиф/Корти Милли/ДС/Эсхата) — не подключены, есть только каркас (`IPaymentProvider`/`IPaymentRepository`).
- Реальный SMS-провайдер — OTP в dev-режиме пишется в лог, не отправляется.
- OAuth Google/Apple — `auth.oauth.not_implemented` (заглушка, 501).
- Telegram-бот, ИИ-помощник, лояльность — этап 2 по ТЗ, не реализованы.
- Тёмная тема применена как инфраструктура + референсные экраны; не все страницы прошли полный визуальный проход в dark-режиме.
- PWA-иконка — временный SVG (favicon), нет полного набора PNG/maskable-иконок для всех платформ.
