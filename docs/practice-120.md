# «Чудо Обувь» за 120 минут с готовой БД

Цель тренировки — открыть пустой проект и провести один заказ от логина до изменения остатка. Затем добавить работу сотрудника. Время ниже — ориентир для репетиции. Это не официальная разбивка баллов.

## Первое упражнение на 20 минут

1. Создай отдельное «Приложение Windows Forms» (.NET 10 в этом решении). Установи через NuGet Microsoft.Data.SqlClient. Проверь заранее, что пакет доступен на учебном ПК. Оставь стандартный Program.cs, в Application.Run укажи new LoginForm(). В исходном проекте точка входа находится в Common.cs.
2. Переименуй стартовую форму в LoginForm. Открой конструктор Shift+F7, панель элементов Ctrl+Alt+X, свойства F4. Добавь TextBox и Button. В (Name) поставь txtLogin и btnEnter, в Text кнопки «Войти». У формы AcceptButton = btnEnter. Двойной щелчок по кнопке создаст Click. F7 открывает код.
3. Создай класс DBHelper в пространстве имён своего проекта. Добавь using System.Data и using Microsoft.Data.SqlClient в начало файла. Для локального экземпляра SQL Server и учебной базы demo набери по памяти следующий метод. Если сервер другой, измени Server.

```csharp
static class DBHelper
{
    public static DataTable Query(string sql, params object[] args)
    {
        using var db = new SqlConnection(
            @"Server=.;Database=demo;Integrated Security=True;TrustServerCertificate=True");
        using var adapter = new SqlDataAdapter(sql, db);
        for (int i = 0; i < args.Length; i++)
            adapter.SelectCommand.Parameters.AddWithValue("@p" + i, args[i]);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }
}
```

Для чтения Fill сам откроет закрытое подключение. Перед BeginTransaction открой соединение явно через db.Open(). Параметры @p0, @p1 соответствуют аргументам после SQL по порядку.

4. Внутри созданного Click сначала выведи результат в MessageBox.

```csharp
var users = DBHelper.Query(
    "SELECT id, id_role, CONCAT(Фамилия,' ',Имя,' ',Отчество) AS ФИО FROM Users WHERE Логин = @p0",
    txtLogin.Text.Trim());
if (users.Rows.Count == 0)
{
    MessageBox.Show("Логин не найден");
    return;
}
var row = users.Rows[0];
MessageBox.Show($"{row["ФИО"]} • роль {row["id_role"]}");
```

5. F5. Проверь пустую строку, неизвестный логин и isivanov. Поставь F9 на проверку, F10 для шага. Посмотри users.Rows.Count и row после присваивания. Закрой пример и повтори без подсказок.
6. Замени последнее сообщение на заполнение User.Id, User.Role, User.Name из [Common.cs](../emo/Common.cs). Добавь гостевую кнопку с User.Reset(). Оба пути ведут в один OpenCatalog из [LoginForm.cs](../emo/LoginForm.cs). Одна корзина создаётся на сеанс. Hide скрывает вход, ShowDialog ждёт закрытия каталога, затем сбрось пользователя и верни окно через Show().

## Что нужно уметь написать на C#

| Приём | Упражнение без подсказки |
|---|---|
| Класс, поле, конструктор, this, readonly | Передай DataTable basket в форму и сохрани ссылку в поле. После InitializeComponent() назначь grid.DataSource = basket |
| static, bool, if, return | Напиши IsGuest по Id == 0, IsAdmin по Role == 1, IsStaff для ролей 1 и 2. Спрячь кнопки через Visible |
| int, decimal, DateTime, DateTime?, ?? | Выбери дату заказа или сегодня через orderDate ?? DateTime.Today. Для денег используй decimal и формат N2 |
| foreach, DataRow, приведение типов | Просуммируй (decimal)item["Сумма"] по basket.Rows. Отличай Rows.Count от количества пар в строке |
| События, sender, EventArgs, += | Подключи один обработчик к трём фильтрам. В обработчике клика получи ProductId из карточки |
| using, try/catch, throw | При ошибке записи покажи сообщение, оставь корзину открытой. Очисти её только после успешного SaveOrder |

## Дизайнер по окнам

Сначала задай (Name) для кода, затем Text для пользователя. F4 → молния → выбери событие, впиши имя и нажми Enter. Если подписка уже есть через += в конструкторе, второй раз её не добавляй. Код *.Designer.cs генерирует Visual Studio.

| Что создать | Элементы и свойства | Что должно срабатывать |
|---|---|---|
| [LoginForm](../emo/LoginForm.cs) | PictureBox picLogo, txtLogin, btnEnter, btnGuest | Click → SignIn и GuestSignIn |
| [MainWindow](../emo/MainWindow.cs) | Panel top с Dock=Top, logo, heading, userName справа, TextBox search, ComboBox category и sort, кнопки cart, orders, exit. FlowLayoutPanel list с Dock=Fill, AutoScroll=True, FlowDirection=TopDown, WrapContents=False | search.TextChanged и оба SelectedIndexChanged → FilterChanged. cart и orders → OpenCart и OpenOrders. exit.DialogResult=Cancel |
| [ProductCard](../emo/ProductCard.cs) | Добавить → Пользовательский элемент управления Windows Forms. PictureBox photo слева, Label title и details по центру, price справа. Оставь конструктор без параметров для дизайнера | В конструкторе с DataRow и EventHandler подключи Click += open. Дочерним элементам назначь ClickInsideCard, вызывающий OnClick(e). Иначе фото перекрывает клик |
| [ProductForm](../emo/ProductForm.cs) | photo, Panel infoPanel с Label details, ComboBox size с DisplayMember=Размер, NumericUpDown count с Minimum=1, add, close | size.SelectedValueChanged → UpdateLimit, add.Click → AddItem. close.DialogResult=Cancel |
| [CartForm](../emo/CartForm.cs) | DataGridView grid, Label total, ComboBox customer с DisplayMember=ФИО и ValueMember=id, DateTimePicker date, NumericUpDown quantity от 1, кнопки choose, change, remove, confirm, cancel, back | grid.SelectionChanged → ShowQuantity, date.ValueChanged → RefreshTotal. Кнопки вызывают ChooseProducts, ChangeQuantity, RemoveItem, ConfirmOrder. back возвращает Cancel, cancel возвращает Abort. FormClosing → CheckCancellation |
| [OrdersForm](../emo/OrdersForm.cs) | Две DataGridView orders и items, заголовки, DateTimePicker date, кнопки add, addPosition, delete, save, remove, back | orders.SelectionChanged → ShowItems. Кнопки вызывают CreateOrder, AddPosition, DeleteOrder, SaveDate, DeletePosition. back возвращает Cancel |

- Для ComboBox установи DropDownStyle=DropDownList. В Items категории добавь «Все категории», затем загрузи Categories. В sort добавь возрастание и убывание цены. Сначала установи оба SelectedIndex=0, затем подпишись на изменения.
- Для DataGridView задай ReadOnly=True, MultiSelect=False, AllowUserToAddRows=False, AllowUserToDeleteRows=False, SelectionMode=FullRowSelect, AutoSizeColumnsMode=Fill. После привязки скрой id. Для выбора строки используй (grid.CurrentRow?.DataBoundItem as DataRowView)?.Row. Обработай null.
- Для фото поставь SizeMode=Zoom. Добавь Resources с PNG и icon.ico, в свойствах файлов выбери копирование при изменении. Проверь папку рядом с exe. Для отсутствующего фото используй picture.png. См. [Ui.Photo](../emo/Ui.cs).
- Оформление по памятке проекта — Calibri, белый фон, светлый RGB(210,246,231), акцент RGB(112,178,175). Добавь ToolTip tips, у кнопок заполни ToolTip on tips. Для ФИО справа используй Anchor=Top, Right.

## Четыре задачи на данные

### 1. Каталог

В SSMS сначала выведи товары и категории. Добавь производство и подкатегорию. Затем собери остаток и цену. Сверяйся с Products и Price в [DBHelper.cs](../emo/DBHelper.cs). Попробуй отдельно выполнить такой запрос на исходной базе.

```sql
DECLARE @date date = '20260515';
SELECT p.id, p.[Наименование товара],
       (SELECT ISNULL(SUM(s.[count]), 0)
        FROM Stock_items s WHERE s.id_tovar = p.id) AS Всего,
       CASE WHEN EXISTS (
           SELECT 1 FROM Order_stock l
           JOIN Orders_import o ON o.id = l.id_order
           JOIN Stock_items s ON s.id = l.id_stock_items
           WHERE s.id_tovar = p.id AND DATEDIFF(month, o.[Дата заказа], @date) = 1
       ) THEN p.Цена ELSE ROUND(p.Цена * 0.75, 2) END AS Цена
FROM Products p WHERE p.id = 1;
```

Для 15 мая 2026 ожидается 2 190,00 ₽. Поменяй дату на 15 апреля и получи 1 642,50 ₽. Скидка относится ко всей модели за предыдущий календарный месяц. Остаток суммируй отдельно от истории заказов, иначе JOIN может умножить пары. При 3 парах фон RGB(255,128,128), при 4 и 5 фон обычный и надпись «мало», от 6 — «много».

Для ускорения можно использовать уже предусмотренные аргументы Products вместо переворота карточек через BringToFront. В тренировочной версии вызывай Reload при изменении любого фильтра. Внутри Reload замени получение данных следующим вызовом и убери обратный вызов FilterChanged, чтобы избежать рекурсии.

```csharp
var products = DBHelper.Products(
    text: search.Text.Trim(),
    category: category.SelectedIndex == 0 ? "" : category.Text,
    descending: sort.SelectedIndex == 1, date: orderDate);
```

Так проще воспроизвести код, но каждый символ вызовет запрос и перерисовку. В оригинале поиск по названию и описанию выполняется в памяти. В обоих вариантах проверь совместную работу трёх условий и их сохранение после возврата.

### 2. Выбор размера и корзина

Запомни три ключа. Products.id открывает модель. Stock_items.id определяет модель с конкретным размером и служит ключом корзины. Orders_import.id определяет заказ. Sizes.id сам по себе не определяет товар.

1. Реализуй CreateBasket. Столбцы по порядку — id (int), Наименование товара и Производство (string), Размер (decimal), Количество (int), Цена (decimal). Затем добавь ключ и вычисляемую колонку.

```csharp
basket.PrimaryKey = new[] { basket.Columns["id"]! };
basket.Columns.Add("Сумма", typeof(decimal), "Количество * Цена");
```

2. В GetSizes соедини Stock_items и Sizes по id_sizes, отфильтруй по id_tovar. Выведи s.id, Размер и s.count AS Доступно. Вычти уже выбранные пары через basket.Rows.Find(stockId). Для выбора оставь Доступно > 0, назначь count.Maximum.
3. В AddItem найди строку тем же способом. Если её нет, вызови Rows.Add с шестью значениями. Иначе увеличь Количество. Закрой окно через DialogResult.OK. Склад пока не меняется.
4. В корзине потренируй изменение, удаление и итог. «Назад» сохраняет личную корзину, «Отказаться» после подтверждения очищает. Для нового заказа сотрудника передай отдельную таблицу. При смене даты перечитай цены через Reprice.

### 3. Сохранение

Перепиши SaveOrder без подсказки сначала только для нового заказа. Затем добавь пополнение существующего.

1. Проверь клиента и непустую корзину. Открой SqlConnection, BeginTransaction и SqlCommand с этой транзакцией.
2. INSERT INTO Orders_import с OUTPUT INSERTED.id и ExecuteScalar возвращает номер. Для существующего заказа проверь его номер и дату.
3. В цикле задай параметры для строки. Выполни UPDATE Stock_items SET [count] = [count] - @qty WHERE id = @stock AND [count] >= @qty AND @qty > 0. Если ExecuteNonQuery вернул 0, выброси исключение.
4. Увеличь Количество в Order_stock по паре id_order и id_stock_items. Если @@ROWCOUNT = 0, вставь строку. Commit выполняется один раз после цикла. При ошибке до Commit освобождение транзакции через using откатит изменения.
5. На учебной копии проверь заказ из двух позиций, для второй задай нехватку. Первая должна остаться на складе, новый заказ не должен сохраниться.

### 4. Заказы

Верхняя таблица получает Orders(), нижняя — OrderItems(id) для текущей строки. Цены зависят от даты заказа. После изменения обновляй обе таблицы, после закрытия окна обнови каталог. При удалении сначала верни пары на склад, затем удали строки состава и пустой заказ в одной транзакции.

| Вход на исходных данных | Проверка |
|---|---|
| Гость | Доступны поиск, фильтр, сортировка, просмотр. Покупка скрыта |
| asidorova | Можно оформить личный заказ. Список заказов скрыт |
| negorov | Можно выбрать клиента и дату нового заказа, открыть состав, дополнить и удалить заказ |
| isivanov | Дополнительно можно изменить дату оформленного заказа и удалить отдельную позицию |

## Два дня по шесть часов чистой практики

| День | Минуты | Задача |
|---|---:|---|
| 1 | 60 | Выполни первое упражнение, повтори с пустого проекта, добавь гостя и роли |
| 1 | 60 | Собери формы в дизайнере. Проверь переходы и возврат без SQL |
| 1 | 90 | Напиши SQL каталога, отладь две даты, выведи карточки с фото и фильтрами |
| 1 | 90 | Сделай размеры и корзину. Повтори добавление того же размера, затем другого |
| 1 | 60 | Закрой исходники. В новом проекте повтори вход → каталог → открытие товара. Запиши места, где пришлось подсмотреть |
| 2 | 75 | Напиши и проверь SaveOrder и DeleteOrder на учебной копии |
| 2 | 60 | Реализуй две таблицы заказов, права, смену даты и добавление позиции |
| 2 | 45 | Повтори по памяти самые медленные фрагменты первого дня |
| 2 | 120 | Полный прогон с пустого проекта и готовой БД. Без просмотра решения |
| 2 | 60 | Разбери ошибки и повтори два самых медленных этапа с таймером |

## Таймер экзамена

| Минуты | Что уже работает к концу этапа |
|---|---|
| 0–10 | Проект запускается, пакет установлен, запрос к Users проходит, ресурсы копируются |
| 10–20 | Вход, гость, ФИО, видимость кнопок, выход |
| 20–50 | Каталог с карточками, ценой, остатком, поиском, фильтром и сортировкой |
| 50–65 | Открывается товар, доступны размеры и количество, повторная позиция объединяется |
| 65–90 | Корзина, итог, изменение и удаление строки, подтверждение, запись заказа и списание |
| 90–110 | Список и состав заказов, действия менеджера и администратора по мере готовности |
| 110–120 | Перезапуск, проверка ролей, заказа, остатков и файлов сдачи по заданию |

Если на 50-й минуте каталог ещё пуст, временно привяжи результат запроса к DataGridView. Проверь данные и открытие модели по id, затем верни карточки. Таблица не воспроизводит требуемый вид карточек. Если на 90-й минуте нет записи заказа, закончи её до расширенных действий сотрудника. Оставь время на запуск.

## Где легко потерять время в этом репозитории

- Используй LoginForm и методы DBHelper без конечной цифры 1. В Products1, Price1 и других копиях встречаются опечатки SQL. Они могут компилироваться как строки и падать только при выполнении.
- В старом designer.md имена некоторых обработчиков отличаются. Сверяйся с подписками в актуальном конструкторе и *.Designer.cs. В Ui.Setup уже есть подписка TextChanged для NumericUpDown.
- В README есть устаревшая фраза про отсутствие транзакций. В текущих SaveOrder и DeleteOrder они есть. В Common.cs общий обработчик ошибок закомментирован. Для тренировки обрабатывай ошибки подключения и сохранения в формах.
