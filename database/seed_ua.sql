-- Ukrainian demo data. Run after seed.sql on the same database:
--   docker compose exec -T postgres psql -U postgres -d news_recommender < database/seed_ua.sql
-- Then run recommendation-api/seed_embeddings.py and rebuild_profiles.py.

-- ─── Demo user for the mixed-topic posts below (password = "password123") ──────
INSERT INTO "Users" ("Name", "Email", "PasswordHash", "CreatedAt") VALUES
    ('demo_user', 'demo@example.com', '$2a$11$uihUYVFe8KLMbdgZwkl4tuVv5EFTWbcYJPxbU8us27o4yl8ek4vcG', NOW() - INTERVAL '12 days')
ON CONFLICT ("Email") DO NOTHING;

-- ─── Переклад тегів на українську ──────────────────────────────────────────

UPDATE "KeyTags" SET "Name" = 'Технології'  WHERE "Id" = 1;
UPDATE "KeyTags" SET "Name" = 'Подорожі'    WHERE "Id" = 2;
UPDATE "KeyTags" SET "Name" = 'Наука'        WHERE "Id" = 3;
UPDATE "KeyTags" SET "Name" = 'Спорт'        WHERE "Id" = 4;
UPDATE "KeyTags" SET "Name" = 'Культура'     WHERE "Id" = 5;

UPDATE "ClusterTags" SET "Name" = 'Штучний інтелект' WHERE "Id" = 1;
UPDATE "ClusterTags" SET "Name" = 'Програмування'    WHERE "Id" = 2;
UPDATE "ClusterTags" SET "Name" = 'Ґаджети'          WHERE "Id" = 3;
UPDATE "ClusterTags" SET "Name" = 'Європа'            WHERE "Id" = 4;
UPDATE "ClusterTags" SET "Name" = 'Азія'              WHERE "Id" = 5;
UPDATE "ClusterTags" SET "Name" = 'Фізика'            WHERE "Id" = 6;
UPDATE "ClusterTags" SET "Name" = 'Біологія'          WHERE "Id" = 7;
UPDATE "ClusterTags" SET "Name" = 'Футбол'            WHERE "Id" = 8;
UPDATE "ClusterTags" SET "Name" = 'Баскетбол'         WHERE "Id" = 9;
UPDATE "ClusterTags" SET "Name" = 'Кіно'              WHERE "Id" = 10;
UPDATE "ClusterTags" SET "Name" = 'Музика'            WHERE "Id" = 11;

-- ─── Переклад існуючих постів на українську ─────────────────────────────────

UPDATE "Posts" SET "Body" = 'GPT-5 щойно вийшов — і це змінює все. Протестував на задачах з програмування: результати просто неймовірні. Особливо вражає багатокрокове міркування. Нейромережі більше не допоміжний інструмент — вони вже партнери у розробці. #ШІ #нейромережі' WHERE "Id" = 1;

UPDATE "Posts" SET "Body" = 'Знайшов справжню перлину! Латте-арт тут просто на вищому рівні, а щовихідних грає живий джаз. Атмосфера неймовірна — приходжу вже третій тиждень поспіль. Обов''язково до відвідування. #кафе #живамузика' WHERE "Id" = 2;

UPDATE "Posts" SET "Body" = 'Досліджую стародавні руїни в Перу! Масштаби споруд просто захоплюють дух — як люди будували це без сучасних технологій? Кожен камінь тут — це тисяча років історії. #подорожі #історія' WHERE "Id" = 3;

UPDATE "Posts" SET "Body" = 'Новий iPhone 16 Pro вже в руках. Камера зробила величезний крок вперед — нічна зйомка тепер конкурує із дзеркалками. Батарея тримає півтора дня при активному використанні. #ґаджети #apple' WHERE "Id" = 4;

UPDATE "Posts" SET "Body" = 'Вчора на стадіоні була справжня магія. 90-а хвилина, рахунок 1:1 — і тут наш нападник... Не буду спойлерити для тих, хто ще не дивився. Просто фантастика! #футбол #чемпіонат' WHERE "Id" = 5;

UPDATE "Posts" SET "Body" = 'Вчені виявили новий механізм роботи пам''яті. Виявляється, поки ми спимо, мозок не просто зберігає спогади — він їх переписує й оптимізує. Джерело в коментарях. #наука #нейробіологія' WHERE "Id" = 6;

UPDATE "Posts" SET "Body" = 'Rust проти Go у 2025 році — мій особистий досвід після двох років використання обох у продакшені. Rust виграє за продуктивністю, Go — за швидкістю розробки та наймом команди. Що обрати? #програмування #бекенд' WHERE "Id" = 7;

UPDATE "Posts" SET "Body" = 'Токіо — це інша планета. За три дні не встиг навіть поверхово охопити один район. Повертаюся через місяць із нормальним планом і повним блокнотом рекомендацій. #токіо #азія #подорожі' WHERE "Id" = 8;

UPDATE "Posts" SET "Body" = 'Переглянув новий фільм Вільньова. Як завжди — повільно, красиво, і думаєш про це ще три дні після перегляду. Операторська робота на рівні найкращих його картин. Шедевр. #кіно #артхаус' WHERE "Id" = 9;

UPDATE "Posts" SET "Body" = 'ЛеБрон у 40 років все ще домінує на майданчику. Це вже не просто спорт — це біологія і залізна дисципліна. Хтось поясніть, як це взагалі можливо. #баскетбол #нба' WHERE "Id" = 10;

-- ─── Скидання старих embeddings і зв'язків (будуть перегенеровані) ──────────

UPDATE "ClusterTags" SET "TagEmbedding" = NULL;
UPDATE "Posts"       SET "PostEmbedding" = NULL;
DELETE FROM "PostClusterTags";
DELETE FROM "UserInterestProfiles";
DELETE FROM "PostTrendingScores";

-- ─── Нові пости: alex_tech — Технології ──────────────────────────

INSERT INTO "Posts" ("Body", "OwnerId", "CreatedAt", "UpdatedAt") VALUES
(
  'ChatGPT-4o тепер розмовляє як людина — перебиває, сміється, навіть "думає" вголос. Тестував годину: моменти, коли забуваєш, що говориш з ботом. ШІ-асистенти вийшли на новий рівень. #ШІ #ChatGPT',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'alex@example.com'), NOW() - INTERVAL '9 days', NOW() - INTERVAL '9 days'
),
(
  'TypeScript 5.5 вийшов тихо, але зміни суттєві. Inferred type predicates нарешті в мові — більше не потрібно дублювати типи вручну. Якщо ти ще не оновився, саме час. #TypeScript #програмування',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'alex@example.com'), NOW() - INTERVAL '8 days', NOW() - INTERVAL '8 days'
),
(
  'MacBook M4 Ultra — монстр у тихому корпусі. Запустив локально Llama 70B без свопу, рендер у Final Cut за 40 секунд. Для розробників це найкращий ноутбук, що будь-коли існував. #apple #ґаджети',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'alex@example.com'), NOW() - INTERVAL '7 days', NOW() - INTERVAL '7 days'
),
(
  'GitHub Copilot тепер пояснює свій код і пропонує альтернативи. Найбільша зміна — агентний режим, де він сам пише тести. Продуктивність виросла в рази, але треба уважно перевіряти edge cases. #ШІ #інструменти',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'alex@example.com'), NOW() - INTERVAL '6 days', NOW() - INTERVAL '6 days'
),
(
  'Neovim vs VS Code у 2025 — вічна дискусія. Після трьох місяців на Neovim повертаюся до Cursor. Не тому що поганий, а тому що AI-інтеграція там просто на іншому рівні. #редактор #програмування',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'alex@example.com'), NOW() - INTERVAL '5 days', NOW() - INTERVAL '5 days'
),
(
  'WebAssembly нарешті дорослішає. Figma, AutoCAD у браузері — це вже реальність. Наступний крок — серверний WASM без контейнерів. Слідкую за цим напрямком дуже уважно. #WebAssembly #веброзробка',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'alex@example.com'), NOW() - INTERVAL '4 days', NOW() - INTERVAL '4 days'
),
(
  'Docker vs Podman у 2025: нарешті перейшов на Podman у локальній розробці. Rootless за замовчуванням, сумісний з docker-compose, і без демона. Навіщо я чекав так довго? #docker #devops',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'alex@example.com'), NOW() - INTERVAL '3 days', NOW() - INTERVAL '3 days'
),
(
  'Python 3.13 — найцікавіший реліз за роки. GIL тепер опціональний, JIT-компілятор у експериментальному режимі. Для ML-задач це може стати справжньою революцією. #Python #програмування',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'alex@example.com'), NOW() - INTERVAL '2 days', NOW() - INTERVAL '2 days'
),
(
  'Порівняв Claude API та OpenAI API на реальних задачах: форматування, слідування інструкціям, довгий контекст. Результати несподівані — розповім детально у наступному пості. #ШІ #API',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'alex@example.com'), NOW() - INTERVAL '1 day', NOW() - INTERVAL '1 day'
),
(
  'Відкритий ШІ наступає. Llama 3.1 405B тепер порівнянна з GPT-4 на більшості бенчмарків, а запускається локально. Ера монополії закритих моделей добігає кінця. #ШІ #openSource',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'alex@example.com'), NOW() - INTERVAL '12 hours', NOW() - INTERVAL '12 hours'
);

-- ─── Нові пости: travel_bug — Подорожі ───────────────────────────

INSERT INTO "Posts" ("Body", "OwnerId", "CreatedAt", "UpdatedAt") VALUES
(
  'Прага в листопаді — найкращий вибір. Туристів майже нема, кава коштує копійки, а Карлів міст вранці — наче твій особистий. Старий світ у найкращому вигляді. #Прага #Європа',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'travel@example.com'), NOW() - INTERVAL '9 days', NOW() - INTERVAL '9 days'
),
(
  'Балі зустріло мене тропічним дощем і найкращими хвилями в житті. Школа серфінгу в Чангу — 5 занять і вже стоїш на дошці. Острів богів виправдовує кожен стереотип. #Балі #серфінг',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'travel@example.com'), NOW() - INTERVAL '8 days', NOW() - INTERVAL '8 days'
),
(
  'Марокко — це інший вимір. Медіна Феса настільки заплутана, що навіть Google Maps здається після двох кварталів. Але саме в цьому вся краса. #Марокко #Африка',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'travel@example.com'), NOW() - INTERVAL '7 days', NOW() - INTERVAL '7 days'
),
(
  'Ісландія в лютому: дорого, темно, і абсолютно варто. Побачив північне сяйво в третій вечір — стояв на морозі годину і не міг зрушити з місця. Незабутньо. #Ісландія #Європа',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'travel@example.com'), NOW() - INTERVAL '6 days', NOW() - INTERVAL '6 days'
),
(
  'Вулиці Сеулу о 2 ночі — це окреме явище. Пор''ядок, безпека, рамен за 2 долари на кожному розі. Корея перевернула мої уявлення про Азію. #Сеул #Азія',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'travel@example.com'), NOW() - INTERVAL '5 days', NOW() - INTERVAL '5 days'
),
(
  'Барселона — місто, яке живе вночі. Саграда Фамілія вдень, тапас-бар до 3-ї ночі, пляж зранку. Ритм тут зовсім інший, і він затягує. #Барселона #Іспанія',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'travel@example.com'), NOW() - INTERVAL '4 days', NOW() - INTERVAL '4 days'
),
(
  'Ханой: вуличний фо за 1 долар о 7 ранку — найкращий сніданок у моєму житті. В''єтнам вражає не пам''ятками, а повсякденним ритмом справжнього азійського міста. #В''єтнам #Азія',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'travel@example.com'), NOW() - INTERVAL '3 days', NOW() - INTERVAL '3 days'
),
(
  'Швейцарські Альпи у вересні: туристів менше, а краєвиди ті самі. Піший маршрут із Гріндельвальда до Фірста — 4 години й ти розумієш, чому це найщасливіша країна світу. #Швейцарія #хайкінг',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'travel@example.com'), NOW() - INTERVAL '2 days', NOW() - INTERVAL '2 days'
),
(
  'Єгипет: пірамідам 4500 років, а туристам вже набридли. Але якщо встати о 5 ранку і прийти до Гізи першим — розумієш чому це одне із семи чудес. #Єгипет #Африка',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'travel@example.com'), NOW() - INTERVAL '1 day', NOW() - INTERVAL '1 day'
),
(
  'Амстердам на велосипеді — єдиний правильний спосіб. Канали, тюльпани, музей Ван Гога і найкраще какао в житті. Нідерланди несправедливо недооцінені. #Амстердам #Нідерланди',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'travel@example.com'), NOW() - INTERVAL '6 hours', NOW() - INTERVAL '6 hours'
);

-- ─── Нові пости: sci_nerd — Наука ────────────────────────────────

INSERT INTO "Posts" ("Body", "OwnerId", "CreatedAt", "UpdatedAt") VALUES
(
  'ЦЕРН оголосив про сліди нової частинки — можливо, перший прямий доказ фізики за межами Стандартної моделі. Якщо підтвердиться, це перепише підручники. Слідкую за кожним оновленням. #фізика #ЦЕРН',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'sci@example.com'), NOW() - INTERVAL '9 days', NOW() - INTERVAL '9 days'
),
(
  'Знайшли нову екзопланету в зоні придатності для життя всього за 40 світлових років. Атмосфера із слідами водяної пари. Це ще не відповідь, але вже дуже гучне запитання. #астрономія #наука',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'sci@example.com'), NOW() - INTERVAL '8 days', NOW() - INTERVAL '8 days'
),
(
  'CRISPR-Cas9 знову в новинах: вперше вилікували спадкову хворобу серця у дорослих пацієнтів. Редагування геному вийшло з лабораторії в клініку. Ера генної терапії почалася. #біологія #медицина',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'sci@example.com'), NOW() - INTERVAL '7 days', NOW() - INTERVAL '7 days'
),
(
  'Квантовий комп''ютер від Google розв''язав задачу за 5 хвилин, на яку класичному суперкомп''ютеру потрібно 47 років. Квантова перевага — вже не теорія. #квантовіобчислення #фізика',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'sci@example.com'), NOW() - INTERVAL '6 days', NOW() - INTERVAL '6 days'
),
(
  'Темна матерія складає 27% всесвіту, але ми досі не знаємо що це. Нові дані з телескопа Джеймса Вебба звужують коло можливих пояснень. Загадка глибшає. #фізика #космос',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'sci@example.com'), NOW() - INTERVAL '5 days', NOW() - INTERVAL '5 days'
),
(
  'Восьминоги редагують власну РНК у відповідь на зміну температури. Без мутацій ДНК. Це перший відомий приклад адаптивного редагування РНК у природі. Еволюція ніколи не перестає дивувати. #біологія #наука',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'sci@example.com'), NOW() - INTERVAL '4 days', NOW() - INTERVAL '4 days'
),
(
  'AlphaFold 3 передбачає структури не тільки білків, але й ДНК, РНК та малих молекул. За два роки вона вирішила задачу, яка стояла перед біологією 50 років. Це змінить фармацевтику назавжди. #біологія #ШІ',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'sci@example.com'), NOW() - INTERVAL '3 days', NOW() - INTERVAL '3 days'
),
(
  'Зонд Curiosity знайшов на Марсі органічні молекули, що могли утворитися лише біологічним шляхом. Офіційна позиція NASA обережна, але в науковій спільноті вже піднімаються хвилі. #марс #астрономія',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'sci@example.com'), NOW() - INTERVAL '2 days', NOW() - INTERVAL '2 days'
),
(
  'Гриби спілкуються електричними імпульсами — і схема цих сигналів нагадує мовні патерни. 50 різних "слів". Чи це свідомість? Чи просто хімія? Питання відкрите. #біологія #наука',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'sci@example.com'), NOW() - INTERVAL '1 day', NOW() - INTERVAL '1 day'
),
(
  'Теорія струн нарешті перевіряється експериментом? Нова стаття в Nature описує непрямий спосіб тестування через квантову заплутаність. Якщо вийде — це Нобель. #фізика #теоріяструн',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'sci@example.com'), NOW() - INTERVAL '4 hours', NOW() - INTERVAL '4 hours'
);

-- ─── Нові пости: cooluser123 — Культура + Технології ─────────────

INSERT INTO "Posts" ("Body", "OwnerId", "CreatedAt", "UpdatedAt") VALUES
(
  'Третій сезон "Гри в кальмара" — і знову не відпускає до фіналу. Netflix навчився робити з корейського контенту всесвіт. Після перегляду хочеться й читати корейську літературу. #серіали #кіно',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'cool@example.com'), NOW() - INTERVAL '9 days', NOW() - INTERVAL '9 days'
),
(
  'Ганс Циммер написав саундтрек до Dune так, що фільм починається ще до першого кадру. Слухаю окремо від фільму і кожного разу отримую мурашки. Це мистецтво у чистому вигляді. #музика #кіно',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'cool@example.com'), NOW() - INTERVAL '8 days', NOW() - INTERVAL '8 days'
),
(
  'ШІ-арт на великих аукціонах — і знову суперечки. Хтось каже "це не мистецтво", а Christie''s продає за $2 млн. Мабуть, мистецтво — це те, за що хтось готовий платити. #ШІ #мистецтво',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'cool@example.com'), NOW() - INTERVAL '7 days', NOW() - INTERVAL '7 days'
),
(
  'Spotify Wrapped 2025 показав мій реальний музичний смак — і мені трохи соромно. 847 годин одного виконавця. Алгоритм знає мене краще за мене самого. #музика #стрімінг',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'cool@example.com'), NOW() - INTERVAL '6 days', NOW() - INTERVAL '6 days'
),
(
  'Baldur''s Gate 3 досі в топ-10 Steam через рік після виходу. Larian довела: RPG без мікротранзакцій та з повагою до гравця — це те, чого всі хотіли. #ігри #RPG',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'cool@example.com'), NOW() - INTERVAL '5 days', NOW() - INTERVAL '5 days'
),
(
  'Вінілові платівки знову продаються краще за CD вже третій рік поспіль. Це не ностальгія — це молодь до 25 років, яка ніколи не мала програвача. Фізичний носій повертається. #музика #вініл',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'cool@example.com'), NOW() - INTERVAL '4 days', NOW() - INTERVAL '4 days'
),
(
  'Новий Нолан — і знову розбита лінійна оповідь, IMAX і Циммер. Після перегляду "Опенгеймера" я готовий до будь-якого хронометражу від цього режисера. #кіно #Нолан',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'cool@example.com'), NOW() - INTERVAL '3 days', NOW() - INTERVAL '3 days'
),
(
  'TikTok змінив алгоритм — тепер місцевий контент має пріоритет. Мій Ukrainian creator ріст за тиждень 300%. Платформа нарешті дає шанс малим авторам без великого бюджету. #соцмережі #контент',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'cool@example.com'), NOW() - INTERVAL '2 days', NOW() - INTERVAL '2 days'
),
(
  'Подкасти у 2025: слухаю більше ніж дивлюся відео. "Lex Fridman", "Huberman Lab", "Тут і Там" — 3 години на день у навушниках. Це новий формат освіти, і він нікуди не дінеться. #подкасти #медіа',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'cool@example.com'), NOW() - INTERVAL '1 day', NOW() - INTERVAL '1 day'
),
(
  'Дюна, Влада, Голодні ігри — книги знову адаптують і знову по-великому. Але чому завжди скорочують найцікавіший лор? Є серіали де книга краща, а є де навпаки. #кіно #книги',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'cool@example.com'), NOW() - INTERVAL '8 hours', NOW() - INTERVAL '8 hours'
);

-- ─── Нові пости: sport_fan — Спорт ───────────────────────────────

INSERT INTO "Posts" ("Body", "OwnerId", "CreatedAt", "UpdatedAt") VALUES
(
  'Ліга Чемпіонів знову зробила неможливе: дві нічиї у півфінальних відповідях і все вирішилося в серії пенальті. Серце не витримує. Це найкращий клубний турнір у світі. #футбол #ЛігаЧемпіонів',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'sport@example.com'), NOW() - INTERVAL '9 days', NOW() - INTERVAL '9 days'
),
(
  'Шевченко в залі слави FIFA — заслужено і давно пора. Найкращий гравець в історії українського футболу, точка. Наступне покоління має знати про що розповідати онукам. #футбол #Шевченко',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'sport@example.com'), NOW() - INTERVAL '8 days', NOW() - INTERVAL '8 days'
),
(
  'Фінал НБА: OT у сьомій грі. Такого не було з 2016. Останні 2 хвилини — це 40 хвилин реального часу з рекламою, але я дивився кожну секунду не дихаючи. #баскетбол #НБА',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'sport@example.com'), NOW() - INTERVAL '7 days', NOW() - INTERVAL '7 days'
),
(
  'Збірна України вийшла до фіналу відбору. Не треба говорити, що це значить зараз — кожен розуміє. Пишаюся командою і всіма хто за неї вболіває. #футбол #збірнаУкраїни',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'sport@example.com'), NOW() - INTERVAL '6 days', NOW() - INTERVAL '6 days'
),
(
  'Трансферне вікно закрилося з рекордами. €250 млн за одного гравця — це вже не футбол, це фінансовий інструмент. Але якщо він забиватиме — всі забудуть про суму за місяць. #футбол #трансфери',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'sport@example.com'), NOW() - INTERVAL '5 days', NOW() - INTERVAL '5 days'
),
(
  'Олімпіада 2028 в Лос-Анджелесі: вже почав стежити за підготовкою наших атлетів. Українські спортсмени в умовах війни досягають неможливого — це заслуговує окремої розмови. #олімпіада #спорт',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'sport@example.com'), NOW() - INTERVAL '4 days', NOW() - INTERVAL '4 days'
),
(
  'Сінер виграв Australian Open і другий Шолем поспіль. Tennisove покоління після Великої трійки нарешті визначилося зі своїм чемпіоном. Новий король корту — офіційно. #теніс #AusOpen',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'sport@example.com'), NOW() - INTERVAL '3 days', NOW() - INTERVAL '3 days'
),
(
  'Формула 1 у Монако: вузькі вулиці, де обганяти неможливо, і найдорожча нерухомість у світі. Гонка нудна, атмосфера легендарна. Суперечливий Гран-прі, але пропустити не можна. #Ф1 #Монако',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'sport@example.com'), NOW() - INTERVAL '2 days', NOW() - INTERVAL '2 days'
),
(
  'Олександр Усик захистив пояс абсолютного чемпіона. Бокс на найвищому рівні — це шахи в повному темпі. Усик думає мінімум на три ходи вперед. Неймовірний спортсмен. #бокс #Усик',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'sport@example.com'), NOW() - INTERVAL '1 day', NOW() - INTERVAL '1 day'
),
(
  'Спортивне харчування у 2025: креатин і магній — це вже не добавки для культуристів, а базова гігієна для всіх. Плюс сон і зони пульсу важливіші за будь-який протеїн. #спорт #здоров''я',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'sport@example.com'), NOW() - INTERVAL '5 hours', NOW() - INTERVAL '5 hours'
);

-- ─── Нові пости: demo_user — Технології + Наука + Спорт ──────────────

INSERT INTO "Posts" ("Body", "OwnerId", "CreatedAt", "UpdatedAt") VALUES
(
  'ШІ в аналітиці спорту — вже реальність. StatsBomb і Opta збирають 3000 подій за матч. Тренери команд топ-ліг тепер більше довіряють xG, ніж власній інтуїції. #ШІ #спорт',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'demo@example.com'), NOW() - INTERVAL '9 days', NOW() - INTERVAL '9 days'
),
(
  'Науковий подкаст змінив спосіб, яким я споживаю знання. "Lex Fridman" і "Sean Carroll" — 3 години на день, і мозок тримається в тонусі краще за будь-який кофеїн. #наука #подкасти',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'demo@example.com'), NOW() - INTERVAL '8 days', NOW() - INTERVAL '8 days'
),
(
  'Носимі пристрої для спортсменів: Whoop 4.0 відстежує варіабельність серцевого ритму і дає реальну оцінку готовності до тренування. Тепер слухаю тіло, а не графік. #ґаджети #спорт',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'demo@example.com'), NOW() - INTERVAL '7 days', NOW() - INTERVAL '7 days'
),
(
  'Аналіз тактики "високий пресинг" через дані: команди, які пресингують ефективно, витрачають менше енергії ніж здається. Метрика PPDA пояснює чому Клопп і Гвардіола обожнюють цей стиль. #футбол #аналітика',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'demo@example.com'), NOW() - INTERVAL '6 days', NOW() - INTERVAL '6 days'
),
(
  'SpaceX Starship зробив повноцінний орбітальний рейс і повернувся. Ілон Маск може дратувати, але те що він робить із ракетами — це геній інженерії. Марс ближчий ніж будь-коли. #SpaceX #наука',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'demo@example.com'), NOW() - INTERVAL '5 days', NOW() - INTERVAL '5 days'
),
(
  'Wearables для відновлення після тренувань: кільце Oura вимірює температуру шкіри, SpO2 і фази сну. Після місяця використання оптимізував тренування і пробіг виріс на 15%. #спорт #технології',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'demo@example.com'), NOW() - INTERVAL '4 days', NOW() - INTERVAL '4 days'
),
(
  'Біохакінг у 2025: не лише таблетки і голодування. Фотобіомодуляція, дихальні практики Вім Хофа, холодний душ — все це має наукове підґрунтя. Збираю протокол, поділюся результатами. #здоров''я #наука',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'demo@example.com'), NOW() - INTERVAL '3 days', NOW() - INTERVAL '3 days'
),
(
  'Кіберспорт тепер у програмі Азійських ігор. League of Legends, Dota 2, EA Sports FC — медалі. Слідкую за тим, як традиційний спорт намагається знайти спільну мову з ігровою культурою. #кіберспорт #спорт',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'demo@example.com'), NOW() - INTERVAL '2 days', NOW() - INTERVAL '2 days'
),
(
  'ML у медицині: нейромережа виявляє рак підшлункової залози на КТ із точністю 94% — на рік раніше за людину-радіолога. Це не замінить лікарів, але збереже мільйони життів. #ШІ #медицина',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'demo@example.com'), NOW() - INTERVAL '1 day', NOW() - INTERVAL '1 day'
),
(
  'Майбутнє ігор — хмарний стрімінг чи локальне залізо? GeForce NOW проти PS5. Для шутерів затримка ще критична, але для RPG і стратегій хмара вже перемагає. Через 5 років переломний момент. #ігри #технології',
  (SELECT "Id" FROM "Users" WHERE "Email" = 'demo@example.com'), NOW() - INTERVAL '2 hours', NOW() - INTERVAL '2 hours'
);
