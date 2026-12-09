using System;
using System.Threading;
using NUnit.Framework;

namespace addressbook_tests_autoit
{
    public class ContactHelper : HelperBase
    {
        public static string CONTACTWINTITLE = "Contact Editor";

        public ContactHelper(ApplicationManager manager) : base(manager)
        {
        }

        public void Add(ContactData contact)
        {
            aux.WinActivate(WINTITLE);
            Thread.Sleep(500); // Короткая пауза для фокуса

            // 1. Открываем форму создания
            aux.ControlClick(WINTITLE, "", "WindowsForms10.BUTTON.app.0.2c908d58");
            aux.WinWait(CONTACTWINTITLE, "", 5);
            aux.WinActivate(CONTACTWINTITLE);
            Thread.Sleep(500); // Ждем прогрузки полей

            // 2. Вводим текст
            aux.ControlSetText(CONTACTWINTITLE, "", "WindowsForms10.EDIT.app.0.2c908d516", contact.Firstname);
            aux.ControlSetText(CONTACTWINTITLE, "", "WindowsForms10.EDIT.app.0.2c908d513", contact.Lastname);
            Thread.Sleep(200);

            // 3. Сохраняем и ждем закрытия окна (до 5 сек)
            aux.ControlClick(CONTACTWINTITLE, "", "WindowsForms10.BUTTON.app.0.2c908d58");
            aux.WinWaitClose(CONTACTWINTITLE, "", 5);

            // 4. Возвращаемся и обновляем таблицу кликом по заголовку
            aux.WinActivate(WINTITLE);
            Thread.Sleep(300);
            aux.ControlClick(WINTITLE, "", "", "left", 1, 140, 150);
            Thread.Sleep(500); // Ждем перерисовки ListView
        }

        public int GetContactCount()
        {
            aux.WinActivate(WINTITLE);
            Thread.Sleep(1500);

            // Клик по заголовку для синхронизации данных таблицы
            aux.ControlClick(WINTITLE, "", "", "left", 1, 140, 150);
            Thread.Sleep(500);

            // Читаем счетчик контактов
            string countStr = aux.ControlGetText(WINTITLE, "", "[CLASS:WindowsForms10.STATIC.app.0.2c908d5; INSTANCE:5]");

            if (countStr.Contains("/"))
            {
                countStr = countStr.Split('/')[0];
            }

            int.TryParse(countStr.Trim(), out int count);
            return count;
        }

        public void Remove(int index)
        {
            aux.WinActivate(WINTITLE);
            Thread.Sleep(500);

            // 1. Выделяем строку
            aux.ControlClick(WINTITLE, "", "", "left", 1, 100, 190);
            Thread.Sleep(500);

            // 2. Жмем Delete
            aux.ControlClick(WINTITLE, "", "WindowsForms10.BUTTON.app.0.2c908d59");

            // 3. Ждем окно подтверждения (до 3 секунд)
            if (aux.WinWait("Question", "", 3) == 1)
            {
                aux.WinActivate("Question");
                aux.ControlClick("Question", "", "WindowsForms10.BUTTON.app.0.2c908d52");
            }
            else
            {
                aux.Send("{ENTER}");
            }

            Thread.Sleep(500); // Короткая пауза после удаления
        }
    }
}