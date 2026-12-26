using System.ComponentModel;

namespace GprcGreeterClientView.ViewModels
{
    public class DepartementViewModel : INotifyPropertyChanged
    {
        public int Id { get; set; }
        private string? name;
        public string? Name 
        {
            get => name;
            set
            {
                if (name != value)
                {
                    name = value;
                    NotifyPropertyChanged(nameof(Name));
                }
            }
        }

        private string? location;
        public string? Location 
        {
            get => location;
            set
            {
                if (location != value)
                {
                    location = value;
                    NotifyPropertyChanged(nameof(Location));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void NotifyPropertyChanged(string info)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(info));
        }

    }
}
