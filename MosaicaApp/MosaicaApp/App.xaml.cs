using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace MosaicaApp
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        // 0 - Гость (только просмотр)
        // 1 - Менеджер/Директор (полный доступ)
        // 2 - Мастер (может редактировать, но не удалять - к примеру)
        public static int CurrentUserRole = 0;

        public static string CurrentUserName = "";
    }
}
