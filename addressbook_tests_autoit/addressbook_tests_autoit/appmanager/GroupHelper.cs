
using System;
using System.Collections.Generic;
using System.Threading;
using NUnit.Framework;

namespace addressbook_tests_autoit
{
    public class GroupHelper : HelperBase
    {
        public static string GROUPWINTITLE = "Group editor";

        public GroupHelper(ApplicationManager manager) : base(manager)
        {
        }

        public void Add(GroupData newGroup)
        {
            OpenGroupsDialogue();
            aux.WinActivate(GROUPWINTITLE);

            // Клик по "New"
            aux.ControlClick(GROUPWINTITLE, "", "WindowsForms10.BUTTON.app.0.2c908d53");
            Thread.Sleep(500); // Ждем появления поле ввода

            aux.Send(newGroup.Name);
            aux.Send("{ENTER}");
            Thread.Sleep(1000); // Ждем, пока программа сохранит группу

            CloseGroupsDialogue();
        }

        private void CloseGroupsDialogue()
        {
            if (aux.WinExists(GROUPWINTITLE) == 1)
            {
                aux.WinActivate(GROUPWINTITLE);
                aux.ControlClick(GROUPWINTITLE, "", "WindowsForms10.BUTTON.app.0.2c908d54"); // Close
                Thread.Sleep(500); // Ждем закрытия окна
            }
        }

        private void OpenGroupsDialogue()
        {
            // Если окно уже открыто, просто активируем
            if (aux.WinExists(GROUPWINTITLE) == 1)
            {
                aux.WinActivate(GROUPWINTITLE);
                return;
            }

            aux.WinActivate(WINTITLE);

            // Клик по "Edit groups"
            aux.ControlClick(WINTITLE, "", "WindowsForms10.BUTTON.app.0.2c908d512");

            // Ждем появления окна до 5 сек.
            aux.WinWait(GROUPWINTITLE, "", 5);

            aux.WinActivate(GROUPWINTITLE);
            Thread.Sleep(500); // Ждем прогрузку дерева (TreeView) полсекунды, чтобы прогрузиться
        }

        public List<GroupData> GetGroupList()
        {
            List<GroupData> list = new List<GroupData>();
            OpenGroupsDialogue();

            // Используем INSTANCE:1, чтобы AutoIt точно нашел дерево (защита от смены хэша)
            string treeControl = "[CLASS:WindowsForms10.SysTreeView32.app.0.2c908d5; INSTANCE:1]";

            // Читаем количество элементов внутри скрытого корня "#0"
            string countStr = aux.ControlTreeView(GROUPWINTITLE, "", treeControl, "GetItemCount", "#0", "");
            int count = int.Parse(countStr);

            for (int i = 0; i < count; i++)
            {
                // Читаем текст: корень (#0) -> группа (i)
                string item = aux.ControlTreeView(GROUPWINTITLE, "", treeControl, "GetText", "#0|#" + i, "");

                if (!string.IsNullOrEmpty(item))
                {
                    list.Add(new GroupData() { Name = item.Trim() });
                }
            }

            CloseGroupsDialogue();
            return list;
        }

        public int GetGroupCount()
        {
            OpenGroupsDialogue();
            string treeControl = "[CLASS:WindowsForms10.SysTreeView32.app.0.2c908d5; INSTANCE:1]";

            string countStr = aux.ControlTreeView(GROUPWINTITLE, "", treeControl, "GetItemCount", "#0", "");

            CloseGroupsDialogue();
            return int.Parse(countStr);
        }

        public void Remove(int index)
        {
            OpenGroupsDialogue();
            string treeControl = "[CLASS:WindowsForms10.SysTreeView32.app.0.2c908d5; INSTANCE:1]";

            // 1. Выделяем группу в дереве (по индексу)
            aux.ControlTreeView(GROUPWINTITLE, "", treeControl, "Select", "#0|#" + index, "");
            Thread.Sleep(500);

            // 2. Нажимаем кнопку Delete
            aux.ControlClick(GROUPWINTITLE, "", "WindowsForms10.BUTTON.app.0.2c908d51");
            Thread.Sleep(1500); // Ждем появления окна подтверждения

            // 3. Нажимаем OK в окне подтверждения "Delete group"
            if (aux.WinExists("Delete group") == 1)
            {
                aux.ControlClick("Delete group", "", "WindowsForms10.BUTTON.app.0.2c908d53");
            }
            else
            {
                // Если имя окна отличается, попробуем кликнуть по ID без указания окна
                aux.ControlClick(WINTITLE, "", "WindowsForms10.BUTTON.app.0.2c908d53");
            }
            Thread.Sleep(1500); // Ждем удаления из базы

            CloseGroupsDialogue();
        }
    }
}