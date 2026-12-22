# Changelog

## v0.1.0-mvp

Финализация MVP (Фаза 6): локализация, тема, lite-режим, PWA, обработка ошибок.

### Добавлено

- **i18n**: определение начальной локали по `localStorage` → `Accept-Language` браузера → `ru`; синхронизация локали с заголовком `Accept-Language` на все запросы к API; локализация сообщений ProblemDetails на backend (RU/TJ/EN) через `ErrorLocalization`.
- **Тёмная тема**: CSS-переменные + Tailwind v4 custom dark-variant, анти-FOUC скрипт, `ThemeToggle`, синхронизация с системной темой (`prefers-color-scheme`).
- **Нижняя таб-навигация** для мобильных экранов (Поиск/Карта/Избранное/Профиль).
- **Глобальный ErrorBoundary** и страница 404.
- **Code-splitting**: все страницы кроме главной — `React.lazy`; `MapPage` (maplibre-gl) вынесен в отдельный чанк.
- **PWA**: manifest, service worker (`vite-plugin-pwa`), stale-while-revalidate кэш для каталога и избранного, `OfflineBanner`.
- **Lite-режим**: реакция на `navigator.connection.saveData`/`effectiveType` — отключение загрузки обложек/галереи на медленном соединении.
- **Manage API**: CRUD для кампаний продвижения — `GET /api/v1/manage/venues/{id}/campaigns`, `DELETE /api/v1/manage/venues/{id}/campaigns/{campaignId}` (отмена pending-заявки).
- **Frontend `/manage` и `/admin`**: кабинет заведения (дашборд, профиль, меню, медиа, часы, отзывы, вакансии, продвижение) и админ-раздел (Users/Venues/Moderation/Dictionaries/Collections/Banners/Stats) внутри основного SPA, с guard'ом по ролям (`RequireRole`, декодирует роли из JWT на клиенте).
- **Тесты**: backend-интеграционные тесты на Testcontainers (Postgres+PostGIS, Redis) — IDOR в `/manage/*`, авторизация `verify`, approve-модерация + audit_log, буферизация событий статистики. Playwright e2e smoke-тесты — 404, guard для `/manage`/`/admin`, видимость нижней навигации.
- Документация: `docs/ARCHITECTURE.md`.

### Известные ограничения (см. ARCHITECTURE.md)

- Нет сквозного e2e-теста полного пользовательского флоу (требует backend с детерминированным OTP в e2e-окружении) — покрыты только guard'ы и базовая навигация.
- Фронтенд-guard для `/admin` грубый (целиком, не по вкладкам); детальное разграничение видимости по ролям — только на backend.
- Платежи, реальный SMS, OAuth, Telegram-бот — отложены на этап 2 по ТЗ.
