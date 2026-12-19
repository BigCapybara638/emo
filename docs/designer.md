# Как повторить «Чудо Обувь» в дизайнере WinForms

В проекте события уже назначены. Чтобы посмотреть привязку, открой форму по Shift+F7, выбери кнопку, нажми F4 и значок молнии. Двойной щелчок по самой кнопке в конструкторе откроет код её Click. F7 открывает код формы.

## Первая тренировка

1. В Visual Studio открой решение emo.slnx. Для тренировки с нуля создай проект «Приложение Windows Forms» на .NET 10 и установи пакет Microsoft.Data.SqlClient через NuGet.
2. Через «Добавить → Форма Windows Forms» создай LoginForm. Открой панель элементов по Ctrl+Alt+X. Перетащи TextBox и две Button.
3. Выдели поле, нажми F4. В свойстве (Name) напиши txtLogin. У кнопок задай (Name) btnEnter и btnGuest, а Text поставь «Войти» и «Гость». У самой формы выбери AcceptButton = btnEnter.
4. Выдели btnEnter → F4 → ⚡ → Click. Впиши LoginClick и нажми Enter. Visual Studio создаст метод в LoginForm.cs и подключит его в LoginForm.Designer.cs. Внутри метода напиши код проверки логина. Для btnGuest повтори с GuestClick.
5. Если метод уже есть, выбери его из списка справа от события. Чтобы сменить обработчик, сначала измени привязку здесь. Повторная подписка в конструкторе вызовет метод дважды.
6. Проверь по F5. Enter должен запускать вход, «Гость» должен открывать каталог без корзины.

В Kotlin вызов `button.setOnClickListener { openCart() }` связывает кнопку с действием. Здесь эту связь задаёт строка Click в окне свойств. В коде формы остаётся тело обработчика.

## Какие элементы перетащить

В таблице указаны значения свойства (Name). Для подписей используй Label. На каждую форму и ProductCard добавь ToolTip с именем tips, установи ShowAlways = True. Текст подсказки для конкретной кнопки задаётся в её свойстве ToolTip on tips.

| Форма | Элементы | Свойства |
|---|---|---|
| LoginForm | PictureBox picLogo, TextBox txtLogin, Button btnEnter и btnGuest | AcceptButton = btnEnter |
| MainWindow | Panel top, PictureBox logo, Label heading и userName, TextBox search, ComboBox category и sort, Button cart, orders, exit, FlowLayoutPanel list | У list поставь AutoScroll = True, FlowDirection = TopDown, WrapContents = False. У exit выбери DialogResult = Cancel |
| ProductCard | Создай UserControl. Добавь PictureBox photo, Label title, details, price | У photo выбери SizeMode = Zoom. Для цены одна надпись |
| ProductForm | PictureBox photo, Panel infoPanel с Label details, Label lblSize и lblCount, ComboBox size, NumericUpDown count, Button add и close | У size укажи DisplayMember = Размер. У count поставь Minimum = 1. У close выбери DialogResult = Cancel |
| CartForm | DataGridView grid, Label total, ComboBox customer, DateTimePicker date, NumericUpDown quantity, Button choose, change, remove, confirm, cancel, back | У customer укажи DisplayMember = ФИО, ValueMember = id. У quantity поставь Minimum = 1, Maximum = 2147483647. У cancel выбери DialogResult = Abort, у back поставь Cancel |
| OrdersForm | DataGridView orders и items, Label ordersTitle, itemsTitle и dateLabel, DateTimePicker date, Button add, addPosition, delete, save, remove, back | У back поставь DialogResult = Cancel |

У ComboBox выбери DropDownStyle = DropDownList. В свойствах category открой Items через «…» и впиши «Все категории». Для sort добавь две строки в порядке «Цена по возрастанию», «Цена по убыванию». Категории из БД добавит программа.

Для таблиц задай ReadOnly = True, AllowUserToAddRows = False, AllowUserToDeleteRows = False, MultiSelect = False, SelectionMode = FullRowSelect, AutoSizeColumnsMode = Fill. Столбцы загрузятся вместе с данными.

## Какие события назначить через молнию

| Форма | Элемент | Событие | Метод |
|---|---|---|---|
| LoginForm | btnEnter | Click | LoginClick |
| LoginForm | btnGuest | Click | GuestClick |
| MainWindow | search | TextChanged | FilterChanged |
| MainWindow | category и sort | SelectedIndexChanged | FilterChanged |
| MainWindow | cart | Click | CartClick |
| MainWindow | orders | Click | OrdersClick |
| MainWindow | Сама форма | FormClosing | CatalogClosing |
| ProductCard | photo, title, details, price | Click | ChildClick |
| ProductForm | size | SelectedIndexChanged | SelectSize |
| ProductForm | add | Click | AddItem |
| CartForm | grid | DataBindingComplete | GridLoaded |
| CartForm | grid | SelectionChanged | SelectItem |
| CartForm | date | ValueChanged | DateChanged |
| CartForm | choose | Click | ChooseClick |
| CartForm | change | Click | ChangeClick |
| CartForm | remove | Click | RemoveClick |
| CartForm | confirm | Click | ConfirmOrder |
| CartForm | Сама форма | FormClosing | CartClosing |
| OrdersForm | orders и items | DataBindingComplete | GridLoaded |
| OrdersForm | orders | SelectionChanged | ShowItems |
| OrdersForm | add | Click | AddClick |
| OrdersForm | save | Click | SaveClick |
| OrdersForm | addPosition | Click | AddPosition |
| OrdersForm | delete | Click | DeleteClick |
| OrdersForm | remove | Click | RemoveClick |

Для события формы щёлкни по фону или выбери форму в верхнем списке окна свойств. У ProductCard назначь ChildClick только четырём дочерним элементам. Самой карточке этот метод назначать нельзя, он вызывает её Click.

## Три подписки в коде форм

У NumericUpDown событие TextChanged скрыто в окне свойств. В конструкторе ProductForm после InitializeComponent() добавь `count.TextChanged += CountChanged;`. В CartForm добавь `quantity.TextChanged += QuantityChanged;`. Сигнатуры обоих методов такие же, как у Click. После ввода += можно нажать Tab для генерации обработчика.

В MainWindow.LoadProducts каждая карточка создаётся после загрузки товаров. Внутри foreach между созданием карточки и добавлением в list напиши `card.Click += ProductClick;`.

## Как проверить себя

- Вход гостем, поиск, категория и сортировка работают одновременно.
- Клик по фото, цене или названию открывает один и тот же товар ровно один раз.
- «Назад» из личной корзины сохраняет позиции. «Отказаться от заказа» запрашивает подтверждение.
- В новом заказе у менеджера выбери модель №1. Для исходных данных цена 15 апреля 2026 года равна 1 642,50 ₽, а 15 мая — 2 190,00 ₽. Итог меняется вместе с датой.
- Сохранение даты и удаление отдельной позиции видны администратору.
