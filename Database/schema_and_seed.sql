-- ============================================================================
-- База данных: Отдел кадров ГБОУ ПО «Феодосийский политехнический техникум»
-- Сайт: https://feopoliteh.ru/
-- СУБД: SQLite 3
-- ============================================================================

PRAGMA foreign_keys = ON;

-- 1. Таблица пользователей системы (для авторизации и разграничения прав)
CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Login TEXT NOT NULL UNIQUE,
    PasswordHash TEXT NOT NULL,
    FullName TEXT NOT NULL,
    Role TEXT NOT NULL CHECK (Role IN ('Admin', 'User')),
    IsActive INTEGER NOT NULL DEFAULT 1,
    CreatedAt TEXT NOT NULL DEFAULT (date('now'))
);

-- 2. Таблица подразделений / отделений и цикловых комиссий техникума
CREATE TABLE IF NOT EXISTS Departments (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Code TEXT NOT NULL UNIQUE,
    Name TEXT NOT NULL,
    HeadName TEXT NOT NULL,
    Phone TEXT,
    Room TEXT
);

-- 3. Таблица должностей
CREATE TABLE IF NOT EXISTS Positions (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Title TEXT NOT NULL UNIQUE,
    Category TEXT NOT NULL,
    BaseSalary REAL NOT NULL CHECK (BaseSalary >= 0)
);

-- 4. Таблица сотрудников
CREATE TABLE IF NOT EXISTS Employees (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName TEXT NOT NULL,
    BirthDate TEXT NOT NULL,
    Gender TEXT NOT NULL CHECK (Gender IN ('Мужской', 'Женский')),
    Phone TEXT,
    Email TEXT,
    HireDate TEXT NOT NULL,
    ExperienceYears INTEGER NOT NULL DEFAULT 0 CHECK (ExperienceYears >= 0),
    Status TEXT NOT NULL DEFAULT 'Работает' CHECK (Status IN ('Работает', 'В отпуске', 'На больничном', 'Уволен')),
    DepartmentId INTEGER NOT NULL,
    PositionId INTEGER NOT NULL,
    FOREIGN KEY (DepartmentId) REFERENCES Departments(Id) ON DELETE RESTRICT ON UPDATE CASCADE,
    FOREIGN KEY (PositionId) REFERENCES Positions(Id) ON DELETE RESTRICT ON UPDATE CASCADE
);

-- 5. Таблица кадровых приказов
CREATE TABLE IF NOT EXISTS Orders (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderNumber TEXT NOT NULL UNIQUE,
    OrderDate TEXT NOT NULL,
    OrderType TEXT NOT NULL CHECK (OrderType IN ('Приём на работу', 'Перевод', 'Увольнение', 'Поощрение', 'Командировка')),
    EmployeeId INTEGER NOT NULL,
    Reason TEXT,
    FOREIGN KEY (EmployeeId) REFERENCES Employees(Id) ON DELETE CASCADE ON UPDATE CASCADE
);

-- 6. Таблица отпусков и больничных листов
CREATE TABLE IF NOT EXISTS Leaves (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    EmployeeId INTEGER NOT NULL,
    LeaveType TEXT NOT NULL CHECK (LeaveType IN ('Ежегодный отпуск', 'Учебный отпуск', 'Больничный', 'Без сохранения з/п')),
    StartDate TEXT NOT NULL,
    EndDate TEXT NOT NULL,
    Note TEXT,
    FOREIGN KEY (EmployeeId) REFERENCES Employees(Id) ON DELETE CASCADE ON UPDATE CASCADE
);

-- Индексы для ускорения поиска
CREATE INDEX IF NOT EXISTS IX_Employees_FullName ON Employees(FullName);
CREATE INDEX IF NOT EXISTS IX_Employees_DepartmentId ON Employees(DepartmentId);
CREATE INDEX IF NOT EXISTS IX_Orders_EmployeeId ON Orders(EmployeeId);
CREATE INDEX IF NOT EXISTS IX_Leaves_EmployeeId ON Leaves(EmployeeId);

-- ============================================================================
-- Начальные (тестовые) данные
-- ============================================================================

-- Пользователи:
-- admin / admin123 (Администратор — полный доступ)
-- user  / user123  (Пользователь — только просмотр)
INSERT OR IGNORE INTO Users (Login, PasswordHash, FullName, Role, IsActive) VALUES
('admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Соколова Елена Викторовна (Отдел кадров)', 'Admin', 1),
('user',  'e606e38b0d8c19b24cf0ee3808183162ea7cd63ff7912dbb22b5e803286b4446', 'Петров Алексей Сергеевич (Преподаватель)', 'User', 1);

-- Подразделения техникума
INSERT OR IGNORE INTO Departments (Code, Name, HeadName, Phone, Room) VALUES
('АДМ', 'Администрация техникума', 'Ковалёв Игорь Николаевич', '+7 (36562) 3-11-01', 'Каб. 101'),
('ОКД', 'Отдел кадров и делопроизводства', 'Соколова Елена Викторовна', '+7 (36562) 3-11-05', 'Каб. 104'),
('ОИТ', 'Отделение информационных технологий', 'Мельников Дмитрий Олегович', '+7 (36562) 3-12-14', 'Каб. 205'),
('ОСА', 'Отделение строительства и архитектуры', 'Громова Наталья Павловна', '+7 (36562) 3-12-20', 'Каб. 302'),
('ЭПО', 'Экономико-правовое отделение', 'Тарасенко Ольга Ивановна', '+7 (36562) 3-12-35', 'Каб. 210'),
('ЦКО', 'ЦК общеобразовательных дисциплин', 'Борисова Марина Александровна', '+7 (36562) 3-12-40', 'Каб. 315'),
('ХОЗ', 'Административно-хозяйственный отдел', 'Литвиненко Виктор Петрович', '+7 (36562) 3-11-18', 'Каб. 108');

-- Должности
INSERT OR IGNORE INTO Positions (Title, Category, BaseSalary) VALUES
('Директор техникума', 'Администрация', 85000.00),
('Заместитель директора по УР', 'Администрация', 68000.00),
('Заведующий отделением', 'Администрация', 54000.00),
('Специалист по кадрам', 'Учебно-вспомогательный персонал', 38000.00),
('Преподаватель высшей категории', 'Преподаватели', 48000.00),
('Преподаватель', 'Преподаватели', 39000.00),
('Мастер производственного обучения', 'Преподаватели', 37000.00),
('Системный администратор', 'Учебно-вспомогательный персонал', 42000.00),
('Лаборант', 'Учебно-вспомогательный персонал', 26000.00),
('Главный бухгалтер', 'Администрация', 58000.00);

-- Сотрудники
INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
SELECT 'Ковалёв Игорь Николаевич', '1972-04-15', 'Мужской', '+7 (978) 111-22-01', 'kovalev@feopoliteh.ru', '2010-09-01', 16, 'Работает',
       (SELECT Id FROM Departments WHERE Code='АДМ'), (SELECT Id FROM Positions WHERE Title='Директор техникума')
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE FullName='Ковалёв Игорь Николаевич');

INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
SELECT 'Соколова Елена Викторовна', '1981-08-22', 'Женский', '+7 (978) 111-22-02', 'kadry@feopoliteh.ru', '2014-03-10', 12, 'Работает',
       (SELECT Id FROM Departments WHERE Code='ОКД'), (SELECT Id FROM Positions WHERE Title='Специалист по кадрам')
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE FullName='Соколова Елена Викторовна');

INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
SELECT 'Мельников Дмитрий Олегович', '1985-11-03', 'Мужской', '+7 (978) 111-22-03', 'melnikov@feopoliteh.ru', '2016-09-01', 10, 'Работает',
       (SELECT Id FROM Departments WHERE Code='ОИТ'), (SELECT Id FROM Positions WHERE Title='Заведующий отделением')
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE FullName='Мельников Дмитрий Олегович');

INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
SELECT 'Петров Алексей Сергеевич', '1989-02-19', 'Мужской', '+7 (978) 111-22-04', 'petrov@feopoliteh.ru', '2019-09-01', 7, 'Работает',
       (SELECT Id FROM Departments WHERE Code='ОИТ'), (SELECT Id FROM Positions WHERE Title='Преподаватель высшей категории')
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE FullName='Петров Алексей Сергеевич');

INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
SELECT 'Громова Наталья Павловна', '1978-06-11', 'Женский', '+7 (978) 111-22-05', 'gromova@feopoliteh.ru', '2012-08-25', 14, 'Работает',
       (SELECT Id FROM Departments WHERE Code='ОСА'), (SELECT Id FROM Positions WHERE Title='Заведующий отделением')
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE FullName='Громова Наталья Павловна');

INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
SELECT 'Тарасенко Ольга Ивановна', '1983-01-27', 'Женский', '+7 (978) 111-22-06', 'tarasenko@feopoliteh.ru', '2015-09-01', 11, 'В отпуске',
       (SELECT Id FROM Departments WHERE Code='ЭПО'), (SELECT Id FROM Positions WHERE Title='Заведующий отделением')
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE FullName='Тарасенко Ольга Ивановна');

INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
SELECT 'Борисова Марина Александровна', '1976-09-14', 'Женский', '+7 (978) 111-22-07', 'borisova@feopoliteh.ru', '2011-09-01', 15, 'Работает',
       (SELECT Id FROM Departments WHERE Code='ЦКО'), (SELECT Id FROM Positions WHERE Title='Преподаватель высшей категории')
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE FullName='Борисова Марина Александровна');

INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
SELECT 'Кравченко Максим Андреевич', '1993-05-30', 'Мужской', '+7 (978) 111-22-08', 'kravchenko@feopoliteh.ru', '2021-02-15', 5, 'Работает',
       (SELECT Id FROM Departments WHERE Code='ОИТ'), (SELECT Id FROM Positions WHERE Title='Системный администратор')
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE FullName='Кравченко Максим Андреевич');

INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
SELECT 'Савченко Ирина Владимировна', '1990-12-07', 'Женский', '+7 (978) 111-22-09', 'savchenko@feopoliteh.ru', '2020-09-01', 6, 'На больничном',
       (SELECT Id FROM Departments WHERE Code='ЭПО'), (SELECT Id FROM Positions WHERE Title='Преподаватель')
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE FullName='Савченко Ирина Владимировна');

INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
SELECT 'Волков Сергей Дмитриевич', '1987-07-21', 'Мужской', '+7 (978) 111-22-10', 'volkov@feopoliteh.ru', '2018-09-01', 8, 'Работает',
       (SELECT Id FROM Departments WHERE Code='ОСА'), (SELECT Id FROM Positions WHERE Title='Мастер производственного обучения')
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE FullName='Волков Сергей Дмитриевич');

INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
SELECT 'Миронова Светлана Анатольевна', '1975-03-12', 'Женский', '+7 (978) 111-22-11', 'mironova@feopoliteh.ru', '2011-08-20', 15, 'Работает',
       (SELECT Id FROM Departments WHERE Code='АДМ'), (SELECT Id FROM Positions WHERE Title='Заместитель директора по УР')
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE FullName='Миронова Светлана Анатольевна');

INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
SELECT 'Захарова Татьяна Викторовна', '1979-10-05', 'Женский', '+7 (978) 111-22-12', 'zaharova@feopoliteh.ru', '2013-04-01', 13, 'Работает',
       (SELECT Id FROM Departments WHERE Code='АДМ'), (SELECT Id FROM Positions WHERE Title='Главный бухгалтер')
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE FullName='Захарова Татьяна Викторовна');

INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
SELECT 'Никитин Артём Валерьевич', '1991-07-18', 'Мужской', '+7 (978) 111-22-13', 'nikitin@feopoliteh.ru', '2020-09-01', 6, 'Работает',
       (SELECT Id FROM Departments WHERE Code='ОИТ'), (SELECT Id FROM Positions WHERE Title='Преподаватель')
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE FullName='Никитин Артём Валерьевич');

INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
SELECT 'Сидоренко Анна Юрьевна', '1994-11-24', 'Женский', '+7 (978) 111-22-14', 'sidorenko@feopoliteh.ru', '2022-09-01', 4, 'Работает',
       (SELECT Id FROM Departments WHERE Code='ОИТ'), (SELECT Id FROM Positions WHERE Title='Лаборант')
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE FullName='Сидоренко Анна Юрьевна');

INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
SELECT 'Орлов Владислав Игоревич', '1986-04-09', 'Мужской', '+7 (978) 111-22-15', 'orlov@feopoliteh.ru', '2017-09-01', 9, 'Работает',
       (SELECT Id FROM Departments WHERE Code='ОСА'), (SELECT Id FROM Positions WHERE Title='Преподаватель высшей категории')
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE FullName='Орлов Владислав Игоревич');

INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
SELECT 'Кузнецова Екатерина Романовна', '1992-01-16', 'Женский', '+7 (978) 111-22-16', 'kuznetsova@feopoliteh.ru', '2021-09-01', 5, 'В отпуске',
       (SELECT Id FROM Departments WHERE Code='ОСА'), (SELECT Id FROM Positions WHERE Title='Преподаватель')
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE FullName='Кузнецова Екатерина Романовна');

INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
SELECT 'Белов Николай Степанович', '1980-08-29', 'Мужской', '+7 (978) 111-22-17', 'belov@feopoliteh.ru', '2014-09-01', 12, 'Работает',
       (SELECT Id FROM Departments WHERE Code='ЭПО'), (SELECT Id FROM Positions WHERE Title='Преподаватель высшей категории')
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE FullName='Белов Николай Степанович');

INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
SELECT 'Морозова Дарья Алексеевна', '1995-06-03', 'Женский', '+7 (978) 111-22-18', 'morozova@feopoliteh.ru', '2023-02-01', 3, 'Работает',
       (SELECT Id FROM Departments WHERE Code='ОКД'), (SELECT Id FROM Positions WHERE Title='Специалист по кадрам')
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE FullName='Морозова Дарья Алексеевна');

INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
SELECT 'Попов Евгений Геннадьевич', '1984-12-14', 'Мужской', '+7 (978) 111-22-19', 'popov@feopoliteh.ru', '2016-09-01', 10, 'На больничном',
       (SELECT Id FROM Departments WHERE Code='ЦКО'), (SELECT Id FROM Positions WHERE Title='Преподаватель')
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE FullName='Попов Евгений Геннадьевич');

INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
SELECT 'Фёдорова Людмила Борисовна', '1974-05-22', 'Женский', '+7 (978) 111-22-20', 'fedorova@feopoliteh.ru', '2010-09-01', 16, 'Работает',
       (SELECT Id FROM Departments WHERE Code='ЦКО'), (SELECT Id FROM Positions WHERE Title='Преподаватель высшей категории')
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE FullName='Фёдорова Людмила Борисовна');

INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
SELECT 'Литвиненко Виктор Петрович', '1969-09-08', 'Мужской', '+7 (978) 111-22-21', 'litvinenko@feopoliteh.ru', '2012-03-15', 14, 'Работает',
       (SELECT Id FROM Departments WHERE Code='ХОЗ'), (SELECT Id FROM Positions WHERE Title='Заведующий отделением')
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE FullName='Литвиненко Виктор Петрович');

INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
SELECT 'Зайцев Денис Олегович', '1996-03-27', 'Мужской', '+7 (978) 111-22-22', 'zaitsev@feopoliteh.ru', '2024-09-01', 2, 'Работает',
       (SELECT Id FROM Departments WHERE Code='ОИТ'), (SELECT Id FROM Positions WHERE Title='Лаборант')
WHERE NOT EXISTS (SELECT 1 FROM Employees WHERE FullName='Зайцев Денис Олегович');

-- Кадровые приказы
INSERT OR IGNORE INTO Orders (OrderNumber, OrderDate, OrderType, EmployeeId, Reason) VALUES
('№ 104-К', '2019-09-01', 'Приём на работу', (SELECT Id FROM Employees WHERE FullName='Петров Алексей Сергеевич'), 'Трудовой договор № 45 от 01.09.2019'),
('№ 118-К', '2021-02-15', 'Приём на работу', (SELECT Id FROM Employees WHERE FullName='Кравченко Максим Андреевич'), 'Трудовой договор № 12 от 15.02.2021'),
('№ 205-К', '2024-09-02', 'Перевод', (SELECT Id FROM Employees WHERE FullName='Мельников Дмитрий Олегович'), 'Назначение заведующим отделением ИТ'),
('№ 042-К', '2026-05-18', 'Поощрение', (SELECT Id FROM Employees WHERE FullName='Борисова Марина Александровна'), 'Благодарность за подготовку призёров олимпиады'),
('№ 089-К', '2024-09-01', 'Приём на работу', (SELECT Id FROM Employees WHERE FullName='Зайцев Денис Олегович'), 'Трудовой договор № 67 от 01.09.2024'),
('№ 112-К', '2026-10-12', 'Командировка', (SELECT Id FROM Employees WHERE FullName='Миронова Светлана Анатольевна'), 'Семинар руководителей СПО в г. Симферополь');

-- Отпуска и больничные
INSERT INTO Leaves (EmployeeId, LeaveType, StartDate, EndDate, Note)
SELECT (SELECT Id FROM Employees WHERE FullName='Тарасенко Ольга Ивановна'), 'Ежегодный отпуск', '2026-11-16', '2026-11-30', 'Основной оплачиваемый отпуск по графику'
WHERE NOT EXISTS (SELECT 1 FROM Leaves WHERE Note='Основной оплачиваемый отпуск по графику');

INSERT INTO Leaves (EmployeeId, LeaveType, StartDate, EndDate, Note)
SELECT (SELECT Id FROM Employees WHERE FullName='Савченко Ирина Владимировна'), 'Больничный', '2026-11-20', '2026-11-27', 'Листок нетрудоспособности ЭЛН-78412'
WHERE NOT EXISTS (SELECT 1 FROM Leaves WHERE Note='Листок нетрудоспособности ЭЛН-78412');

INSERT INTO Leaves (EmployeeId, LeaveType, StartDate, EndDate, Note)
SELECT (SELECT Id FROM Employees WHERE FullName='Кузнецова Екатерина Романовна'), 'Учебный отпуск', '2026-11-25', '2026-12-10', 'Справка-вызов на сессию в магистратуре'
WHERE NOT EXISTS (SELECT 1 FROM Leaves WHERE Note='Справка-вызов на сессию в магистратуре');

INSERT INTO Leaves (EmployeeId, LeaveType, StartDate, EndDate, Note)
SELECT (SELECT Id FROM Employees WHERE FullName='Попов Евгений Геннадьевич'), 'Больничный', '2026-11-28', '2026-12-05', 'Листок нетрудоспособности ЭЛН-90215'
WHERE NOT EXISTS (SELECT 1 FROM Leaves WHERE Note='Листок нетрудоспособности ЭЛН-90215');
