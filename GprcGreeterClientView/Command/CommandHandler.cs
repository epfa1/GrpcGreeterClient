using System.Diagnostics;
using System.Windows.Input;

namespace GprcGreeterClientView.Command
{
    public class CommandHandler(Action action, Func<bool> canExecute) : ICommand
    {
        #region Fields
        readonly Action _action = action;
        readonly private Func<bool> _canExecute = canExecute;
        #endregion

        #region ICommand Members
        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        [DebuggerStepThrough]
        public bool CanExecute(object? parameter)
        {
            return _canExecute.Invoke();
        }

        public void Execute(object? parameter)
        {
            _action();
        }
        #endregion // ICommand Members
    }
}
