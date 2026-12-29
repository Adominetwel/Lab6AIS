using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Presentation
{
    public interface IRaisableCommand : ICommand
    {
        /// <summary>
        /// Уведомляет подписчиков интерфейса о необходимости перепроверить доступность команды
        /// </summary>
        void RaiseCanExecuteChanged();
    }
}
