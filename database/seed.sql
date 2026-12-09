-- Seed data for news_recommender
-- Run from the repository root after the backend has created the tables:
--   docker compose exec -T postgres psql -U postgres -d news_recommender < database/seed.sql
-- Or with a local psql: psql -h localhost -U postgres -d news_recommender -f database/seed.sql

-- ─── Key Tags ────────────────────────────────────────────────────────────────
INSERT INTO "KeyTags" ("Name") VALUES
    ('Технологии'),
    ('Путешествия'),
    ('Наука'),
    ('Спорт'),
    ('Культура')
ON CONFLICT ("Name") DO NOTHING;

-- ─── Cluster Tags ─────────────────────────────────────────────────────────────
INSERT INTO "ClusterTags" ("Name", "KeyTagId") VALUES
    ('Искусственный интеллект',  (SELECT "Id" FROM "KeyTags" WHERE "Name" = 'Технологии')),
    ('Программирование',         (SELECT "Id" FROM "KeyTags" WHERE "Name" = 'Технологии')),
    ('Гаджеты',                  (SELECT "Id" FROM "KeyTags" WHERE "Name" = 'Технологии')),
    ('Европа',                   (SELECT "Id" FROM "KeyTags" WHERE "Name" = 'Путешествия')),
    ('Азия',                     (SELECT "Id" FROM "KeyTags" WHERE "Name" = 'Путешествия')),
    ('Физика',                   (SELECT "Id" FROM "KeyTags" WHERE "Name" = 'Наука')),
    ('Биология',                 (SELECT "Id" FROM "KeyTags" WHERE "Name" = 'Наука')),
    ('Футбол',                   (SELECT "Id" FROM "KeyTags" WHERE "Name" = 'Спорт')),
    ('Баскетбол',                (SELECT "Id" FROM "KeyTags" WHERE "Name" = 'Спорт')),
    ('Кино',                     (SELECT "Id" FROM "KeyTags" WHERE "Name" = 'Культура')),
    ('Музыка',                   (SELECT "Id" FROM "KeyTags" WHERE "Name" = 'Культура'))
ON CONFLICT ("Name") DO NOTHING;

-- ─── Users (password = "password123" hashed with BCrypt cost=11) ──────────────
INSERT INTO "Users" ("Name", "Email", "PasswordHash", "CreatedAt") VALUES
    ('alex_tech',    'alex@example.com',    '$2a$11$uihUYVFe8KLMbdgZwkl4tuVv5EFTWbcYJPxbU8us27o4yl8ek4vcG', NOW() - INTERVAL '10 days'),
    ('travel_bug',   'travel@example.com',  '$2a$11$uihUYVFe8KLMbdgZwkl4tuVv5EFTWbcYJPxbU8us27o4yl8ek4vcG', NOW() - INTERVAL '8 days'),
    ('sci_nerd',     'sci@example.com',     '$2a$11$uihUYVFe8KLMbdgZwkl4tuVv5EFTWbcYJPxbU8us27o4yl8ek4vcG', NOW() - INTERVAL '6 days'),
    ('cooluser123',  'cool@example.com',    '$2a$11$uihUYVFe8KLMbdgZwkl4tuVv5EFTWbcYJPxbU8us27o4yl8ek4vcG', NOW() - INTERVAL '4 days'),
    ('sport_fan',    'sport@example.com',   '$2a$11$uihUYVFe8KLMbdgZwkl4tuVv5EFTWbcYJPxbU8us27o4yl8ek4vcG', NOW() - INTERVAL '2 days')
ON CONFLICT ("Email") DO NOTHING;

-- ─── Posts ────────────────────────────────────────────────────────────────────
INSERT INTO "Posts" ("Body", "OwnerId", "CreatedAt", "UpdatedAt") VALUES
    (
        'GPT-5 только что вышел и это меняет всё. Протестировал на задачах по программированию — результаты просто невероятные. Особенно впечатлило рассуждение по многошаговым задачам. #ИИ #нейросети',
        (SELECT "Id" FROM "Users" WHERE "Email" = 'alex@example.com'),
        NOW() - INTERVAL '5 hours', NOW() - INTERVAL '5 hours'
    ),
    (
        'Нашел эту скрытую жемчужину! Латте-арт просто потрясающий, а по выходным здесь играют живой джаз. Обязательно к посещению. #кафе #живаямузыка',
        (SELECT "Id" FROM "Users" WHERE "Email" = 'cool@example.com'),
        NOW() - INTERVAL '2 hours', NOW() - INTERVAL '2 hours'
    ),
    (
        'Исследую древние руины в Перу! История просто захватывает дух. Масштабы сооружений поражают воображение. #путешествия #история',
        (SELECT "Id" FROM "Users" WHERE "Email" = 'travel@example.com'),
        NOW() - INTERVAL '5 hours', NOW() - INTERVAL '5 hours'
    ),
    (
        'Новый iPhone 16 Pro в руках. Камера действительно сделала огромный шаг вперёд — ночная съёмка теперь конкурирует с зеркалками. Батарея держит полтора дня при активном использовании. #гаджеты #apple',
        (SELECT "Id" FROM "Users" WHERE "Email" = 'alex@example.com'),
        NOW() - INTERVAL '1 day', NOW() - INTERVAL '1 day'
    ),
    (
        'Вчера на стадионе была просто магия. 90-я минута, счёт 1:1, и тут наш форвард... Не буду спойлерить для тех кто ещё не смотрел. #футбол #чемпионат',
        (SELECT "Id" FROM "Users" WHERE "Email" = 'sport@example.com'),
        NOW() - INTERVAL '18 hours', NOW() - INTERVAL '18 hours'
    ),
    (
        'Учёные обнаружили новый механизм работы памяти. Оказывается, пока мы спим, мозг не просто сохраняет воспоминания — он их переписывает и оптимизирует. Источник в комментариях. #наука #нейробиология',
        (SELECT "Id" FROM "Users" WHERE "Email" = 'sci@example.com'),
        NOW() - INTERVAL '3 hours', NOW() - INTERVAL '3 hours'
    ),
    (
        'Rust vs Go в 2025 году — мой личный опыт после двух лет использования обоих в продакшене. Rust выигрывает по производительности, Go — по скорости разработки и найму команды. #программирование #backend',
        (SELECT "Id" FROM "Users" WHERE "Email" = 'alex@example.com'),
        NOW() - INTERVAL '2 days', NOW() - INTERVAL '2 days'
    ),
    (
        'Токио — это другая планета. За три дня не успел даже поверхностно охватить один район. Возвращаюсь через месяц с нормальным планом. #токио #азия #путешествия',
        (SELECT "Id" FROM "Users" WHERE "Email" = 'travel@example.com'),
        NOW() - INTERVAL '6 hours', NOW() - INTERVAL '6 hours'
    ),
    (
        'Посмотрел новый фильм Вильнёва. Как всегда — медленно, красиво, и думаешь об этом ещё три дня после просмотра. Операторская работа на уровне лучших его работ. #кино #арткино',
        (SELECT "Id" FROM "Users" WHERE "Email" = 'cool@example.com'),
        NOW() - INTERVAL '12 hours', NOW() - INTERVAL '12 hours'
    ),
    (
        'LeBron в 40 лет всё ещё доминирует. Это уже не спорт — это биология. Кто-нибудь объясните как это работает. #баскетбол #нба',
        (SELECT "Id" FROM "Users" WHERE "Email" = 'sport@example.com'),
        NOW() - INTERVAL '7 hours', NOW() - INTERVAL '7 hours'
    )
ON CONFLICT DO NOTHING;

-- ─── PostClusterTags (link posts to clusters) ─────────────────────────────────
INSERT INTO "PostClusterTags" ("PostId", "ClusterTagId")
SELECT p."Id", ct."Id"
FROM "Posts" p, "ClusterTags" ct
WHERE
    (p."Body" LIKE '%ИИ%' OR p."Body" LIKE '%нейросет%' OR p."Body" LIKE '%GPT%') AND ct."Name" = 'Искусственный интеллект'
    OR (p."Body" LIKE '%программирован%' OR p."Body" LIKE '%Rust%' OR p."Body" LIKE '%backend%') AND ct."Name" = 'Программирование'
    OR (p."Body" LIKE '%гаджет%' OR p."Body" LIKE '%iPhone%' OR p."Body" LIKE '%apple%') AND ct."Name" = 'Гаджеты'
    OR (p."Body" LIKE '%путешестви%' OR p."Body" LIKE '%Перу%' OR p."Body" LIKE '%история%') AND ct."Name" = 'Европа'
    OR (p."Body" LIKE '%токио%' OR p."Body" LIKE '%азия%' OR p."Body" LIKE '%Токио%') AND ct."Name" = 'Азия'
    OR (p."Body" LIKE '%наука%' OR p."Body" LIKE '%нейробиологи%' OR p."Body" LIKE '%мозг%') AND ct."Name" = 'Биология'
    OR (p."Body" LIKE '%футбол%' OR p."Body" LIKE '%стадион%' OR p."Body" LIKE '%чемпионат%') AND ct."Name" = 'Футбол'
    OR (p."Body" LIKE '%баскетбол%' OR p."Body" LIKE '%нба%' OR p."Body" LIKE '%LeBron%') AND ct."Name" = 'Баскетбол'
    OR (p."Body" LIKE '%кино%' OR p."Body" LIKE '%фильм%') AND ct."Name" = 'Кино'
    OR (p."Body" LIKE '%музык%' OR p."Body" LIKE '%джаз%') AND ct."Name" = 'Музыка'
ON CONFLICT DO NOTHING;

-- ─── Interactions ─────────────────────────────────────────────────────────────
INSERT INTO "Interactions" ("UserId", "PostId", "InteractionType", "ViewDurationSeconds", "CreatedAt")
SELECT
    u."Id",
    p."Id",
    3, -- Like
    NULL,
    NOW() - INTERVAL '1 hour'
FROM "Users" u, "Posts" p
WHERE u."Email" = 'travel@example.com'
  AND p."Body" LIKE '%GPT%'
ON CONFLICT DO NOTHING;

INSERT INTO "Interactions" ("UserId", "PostId", "InteractionType", "ViewDurationSeconds", "CreatedAt")
SELECT
    u."Id",
    p."Id",
    5, -- Save
    NULL,
    NOW() - INTERVAL '2 hours'
FROM "Users" u, "Posts" p
WHERE u."Email" = 'sci@example.com'
  AND p."Body" LIKE '%Rust%'
ON CONFLICT DO NOTHING;

INSERT INTO "Interactions" ("UserId", "PostId", "InteractionType", "ViewDurationSeconds", "CreatedAt")
SELECT
    u."Id",
    p."Id",
    1, -- View
    45.0,
    NOW() - INTERVAL '3 hours'
FROM "Users" u, "Posts" p
WHERE u."Email" = 'cool@example.com'
  AND p."Body" LIKE '%футбол%'
ON CONFLICT DO NOTHING;

INSERT INTO "Interactions" ("UserId", "PostId", "InteractionType", "ViewDurationSeconds", "CreatedAt")
SELECT
    u."Id",
    p."Id",
    3, -- Like
    NULL,
    NOW() - INTERVAL '30 minutes'
FROM "Users" u, "Posts" p
WHERE u."Email" = 'sport@example.com'
  AND p."Body" LIKE '%LeBron%'
ON CONFLICT DO NOTHING;
