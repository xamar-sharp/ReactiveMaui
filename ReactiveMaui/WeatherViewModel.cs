using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reactive;
using System.Reactive.Linq;
using ReactiveUI;
using System.Reactive.Disposables;
namespace ReactiveMaui
{
    public class WeatherViewModel : ReactiveObject, IDisposable
    {
        private readonly CompositeDisposable _disposables = new();
        private string _value;
        private DateTime _date;
        private TimeSpan _time;
        public string Value { get => _value; set => this.RaiseAndSetIfChanged(ref _value, value); }
        public DateTime Date { get => _date; set => this.RaiseAndSetIfChanged(ref _date, value); }
        public TimeSpan Time { get => _time; set => this.RaiseAndSetIfChanged(ref _time, value); }
        private readonly IDisposable _dateSubscription;
        private readonly IDisposable _timeSubscription;
        private readonly IDisposable _commonSubscription;
        private readonly IDisposable _ruleUnited;
        private readonly IDisposable _commandSubscription;
        public ReactiveCommand<Unit, Unit> EnterValueCommand { get; set; }//Unit==Void
        public ReactiveCommand<int, string> CustomCommand { get; set; }
        public WeatherViewModel()
        {
            _dateSubscription = this.ObservableForProperty(el => el.Date).Where(el => el.Value != DateTime.MinValue && el.Value != DateTime.MaxValue).
                Subscribe(obsChange => Value += "Date:" + obsChange.Value + ";" + obsChange.Sender);
            _timeSubscription = this.ObservableForProperty(el => el.Time).Where(el => el.Value != TimeSpan.MinValue && el.Value != TimeSpan.MaxValue).
                Subscribe(obsChange => Value += "Time:" + obsChange.Value + ";" + obsChange.Sender);
            _commonSubscription = this.WhenAnyValue(el => el.Date, el => el.Time).
                Subscribe(chValues => Value += $"{chValues.Item1};{chValues.Item2};");
            var throttle1 = this.ObservableForProperty(el => el.Time).Where(el => el.Value == TimeSpan.Parse("13:13:00")).Throttle(TimeSpan.FromSeconds(3)).Select(_ => "Date");
            _ruleUnited = this.ObservableForProperty(el => el.Date).Throttle(TimeSpan.FromSeconds(5)).Where(el => el.Value == DateTime.Now).Select(_ => "Time").Merge(throttle1).
                ObserveOn(RxApp.MainThreadScheduler)
                .Subscribe(ch => Value += " Date/TimeChanged:" + ch);
            IObservable<bool> _canExecute1 = this.WhenAny(el => el.Date, el => el.Time, (changedD, changedT) => changedD.Value != DateTime.Parse("02/02/2022") ||
            changedT.Value != TimeSpan.Parse("10:10:00"));
            EnterValueCommand = ReactiveCommand.CreateFromTask(async () =>
            {
                Value = await Application.Current.MainPage.DisplayPromptAsync("MessageBox Alternate", "Enter value for value view model");
            }, _canExecute1);
            CustomCommand = ReactiveCommand.Create<int, string>((integer) => 
            integer.ToString());//integer==CommandParameter, value будет обрабатываться уже подписчиком
            _commandSubscription = CustomCommand.Subscribe(result =>
            {
                if (result == "456")
                {
                    Value = "SAVED";
                }
                else
                {
                    Value += "??";
                }
            });
            _dateSubscription.DisposeWith(_disposables);
            _timeSubscription.DisposeWith(_disposables);
            _commonSubscription.DisposeWith(_disposables);
            _ruleUnited.DisposeWith(_disposables);
            _commandSubscription.DisposeWith(_disposables);
            CustomCommand.DisposeWith(_disposables);
            EnterValueCommand.DisposeWith(_disposables);
        }
        public void Dispose()
        {
            _disposables.Dispose();
        }
    }
}
