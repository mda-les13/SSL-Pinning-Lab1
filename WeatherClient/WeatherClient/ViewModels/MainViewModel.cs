using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Windows;
using WeatherClient.Models;
using WeatherClient.Services;

namespace WeatherClient.ViewModels
{
    public partial class MainViewModel : INotifyPropertyChanged
    {
        private readonly IWeatherApiClient _weatherApiClient;
        private ObservableCollection<CityWeather> _cities = new();
        private CityWeather? _selectedCity;
        private Visibility _detailsVisibility = Visibility.Collapsed;
        private bool _isLoading;
        private string _statusMessage = "Ready";
        private bool _isConnected = false;
        private string _connectionStatus = "❌ Not connected";
        private PlotModel _temperaturePlotModel = new PlotModel { Title = "24-Hour Temperature Forecast" };

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            System.Diagnostics.Debug.WriteLine($"🔍 PropertyChanged: {propertyName}");
        }

        public MainViewModel(IWeatherApiClient weatherApiClient)
        {
            _weatherApiClient = weatherApiClient;
            InitializePlotModel();
        }

        public ObservableCollection<CityWeather> Cities
        {
            get => _cities;
            set { _cities = value; OnPropertyChanged(); }
        }

        public CityWeather? SelectedCity
        {
            get => _selectedCity;
            set
            {
                if (_selectedCity != value)
                {
                    _selectedCity = value;
                    OnPropertyChanged();
                    HandleSelectedCityChanged(value);
                }
            }
        }
        public Visibility DetailsVisibility
        {
            get => _detailsVisibility;
            set
            {
                _detailsVisibility = value;
                OnPropertyChanged();
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set { _isLoading = value; OnPropertyChanged(); }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(); }
        }

        public bool IsConnected
        {
            get => _isConnected;
            set { _isConnected = value; OnPropertyChanged(); }
        }

        public string ConnectionStatus
        {
            get => _connectionStatus;
            set { _connectionStatus = value; OnPropertyChanged(); }
        }

        public PlotModel TemperaturePlotModel
        {
            get => _temperaturePlotModel;
            set { _temperaturePlotModel = value; OnPropertyChanged(); }
        }

        private void InitializePlotModel()
        {
            TemperaturePlotModel = new PlotModel
            {
                Title = "🌡️ 24-Hour Temperature Forecast",
                Background = OxyColors.White,
                PlotAreaBackground = OxyColors.LightGray
            };

            var xAxis = new DateTimeAxis
            {
                Position = AxisPosition.Bottom,
                StringFormat = "HH:mm",
                IntervalType = DateTimeIntervalType.Hours,
                Title = "Time"
            };

            var yAxis = new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Temperature (°C)",
                Minimum = -30,
                Maximum = 40
            };

            TemperaturePlotModel.Axes.Add(xAxis);
            TemperaturePlotModel.Axes.Add(yAxis);
        }

        [RelayCommand]
        public async Task LoadWeatherAsync()
        {
            IsLoading = true;
            StatusMessage = "📡 Loading data...";

            try
            {
                var weatherData = await _weatherApiClient.GetBelarusWeatherAsync();

                if (weatherData != null)
                {
                    Cities.Clear();
                    foreach (var city in weatherData)
                    {
                        Cities.Add(city);
                    }

                    IsConnected = true;
                    ConnectionStatus = "✅ Connected (SSL Pinning Active)";
                    StatusMessage = $"✅ Data received for {Cities.Count} cities";
                }
                else
                {
                    StatusMessage = "❌ Failed to get data";
                }
            }
            catch (HttpRequestException ex)
            {
                IsConnected = false;
                ConnectionStatus = "❌ SSL/Certificate Error";
                StatusMessage = $"❌ Error: {ex.Message}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"❌ Error: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void HandleSelectedCityChanged(CityWeather? value)
        {
            DetailsVisibility = (value != null) ? Visibility.Visible : Visibility.Collapsed;

            if (value != null)
            {
                StatusMessage = $"📍 Selected: {value.CityName}";
                UpdateChart(value);
            }
        }

        private void UpdateChart(CityWeather city)
        {
            if (city.HourlyForecast == null || city.HourlyForecast.Count == 0)
            {
                return;
            }

            TemperaturePlotModel.Series.Clear();

            var lineSeries = new LineSeries
            {
                Title = $"{city.CityName} - Temperature",
                Color = OxyColors.Blue,
                StrokeThickness = 2,
                MarkerType = MarkerType.Circle,
                MarkerSize = 4
            };

            foreach (var forecast in city.HourlyForecast.Take(24))
            {
                lineSeries.Points.Add(new DataPoint(
                    DateTimeAxis.ToDouble(forecast.Time),
                    forecast.Temperature
                ));
            }

            TemperaturePlotModel.Series.Add(lineSeries);
            TemperaturePlotModel.InvalidatePlot(true);
        }
    }
}
