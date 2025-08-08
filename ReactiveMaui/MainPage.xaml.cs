using ReactiveUI;
using ReactiveUI.Maui;
using System.Reactive.Disposables;
using Microsoft.Maui.Controls;
namespace ReactiveMaui
{
    public partial class MainPage : ContentPage, IViewFor<WeatherViewModel>
    {
        public WeatherViewModel ViewModel { get; set; }
        public MainPage()
        {
            InitializeComponent();
            ViewModel = new();
            this.WhenActivated(disposables =>
            {
                Disposable.Create(() => ViewModel.Dispose()).DisposeWith(disposables);
                // Привязка Date
                this.Bind(ViewModel,
                       vm => vm.Date,
                       v => v.DatePickerControl.Date)
                   .DisposeWith(disposables);

                // Привязка Time
                this.Bind(ViewModel,
                       vm => vm.Time,
                       v => v.TimePickerControl.Time)
                   .DisposeWith(disposables);

                // Привязка Value
                this.OneWayBind(ViewModel,
                              vm => vm.Value,
                              v => v.ValueLabel.Text)
                   .DisposeWith(disposables);

                // Привязка команды
                this.BindCommand(ViewModel,
                              vm => vm.EnterValueCommand,
                              v => v.EnterValueButton)
                   .DisposeWith(disposables);
            });
            this.BindingContext = ViewModel;
        }
        object IViewFor.ViewModel
        {
            get => ViewModel; set => ViewModel = (WeatherViewModel)value;
        }
    }

}
