using System;
using System.Collections.Generic;
using System.Text;

namespace WpfView.ViewManager
{
    public enum ViewType
    {
        Main
    }
    public interface IViewManager
    {
        /// <summary>
        /// Создаёт и открывает окно по его ключу, связывая его с ViewModel
        /// </summary>
        void Show(ViewType viewType);

        /// <summary>
        /// Закрывает окно, связанное с указанным ключом
        /// </summary>
        void Close(ViewType viewType);
    }
}
