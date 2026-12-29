using Presentation;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace WpfView.ViewManager
{
    public class ViewManager : IViewManager
    {
        private readonly Dictionary<ViewType, Func<Window>> _windowFactories;
        private readonly Dictionary<ViewType, Window> _openedWindows = new();
        public ViewManager(MainViewModel mainViewModel)
        {
            _windowFactories = new Dictionary<ViewType, Func<Window>>
            {
                [ViewType.Main] = () =>
                {
                    var window = new MainWindow { DataContext = mainViewModel };
                    window.Loaded += async (_, _) => await mainViewModel.LoadEmployeesAsync();
                    return window;
                }
            };
        }
        public void Show(ViewType viewType)
        {
            if (_openedWindows.TryGetValue(viewType, out var existing))
            {
                existing.Activate();
                return;
            }

            if (!_windowFactories.TryGetValue(viewType, out var factory))
                throw new KeyNotFoundException($"Окно для {viewType} не зарегистрировано.");

            var window = factory();
            window.Closed += (_, _) => _openedWindows.Remove(viewType);
            _openedWindows[viewType] = window;
            window.Show();
        }
        public void Close(ViewType viewType)
        {
            if (_openedWindows.TryGetValue(viewType, out var window))
                window.Close();
        }
    }

}
