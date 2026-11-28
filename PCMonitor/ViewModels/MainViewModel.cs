using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Threading;
using BL;
using System.Collections.ObjectModel;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace PCMonitor.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly HardwareService _hardwareService;
        private readonly DispatcherTimer _timer;


        //CPU
        private float? _cpuLoad;
        public float? CpuLoad
        {
            get => _cpuLoad;
            set
            {
                _cpuLoad = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CpuLoad)));
            }
        }

        private readonly ObservableCollection<double> _cpuHistory = new();
        public ISeries[] CpuSeries { get; set; }

        public Axis[] CpuYAxes { get; set; } =
        {
            new Axis
            {
                MinLimit = 0,
                MaxLimit = 100,
                MinStep = 25,
                Labeler = value => $"{value}%",

                TextSize = 16,
                LabelsPaint = new SolidColorPaint(SKColor.Parse("#dcdcde")),
                SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#444444"))
                {
                    StrokeThickness = 1
                }
            }
        };

        public Axis[] CpuXAxes { get; set; } =
        {
            new Axis
            {
                MinLimit = 0,
                MaxLimit = 59,
                MinStep = 10,
                Labeler = value => $"{value}s",

                LabelsPaint = null,
                SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#444444"))
                {
                    StrokeThickness = 1
                }
            }
        };

        //GPU
        private float? _gpuLoad;
        private readonly ObservableCollection<double> _gpuHistory = new();
        public ISeries[] GpuSeries { get; set; }

        public float? GpuLoad
        {
            get => _gpuLoad;
            set
            {
                _gpuLoad = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(GpuLoad)));
            }
        }

        public Axis[] GpuXAxes { get; set; } =
        {
            new Axis
            {
                MinLimit = 0,
                MaxLimit = 59,
                MinStep = 10,
                Labeler = value => $"{value}s",

                LabelsPaint = null,
                SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#444444"))
                {
                    StrokeThickness = 1
                }
            }
        };

        public Axis[] GpuYAxes { get; set; } =
        {
            new Axis
            {
                MinLimit = 0,
                MaxLimit = 100,
                MinStep = 25,
                Labeler = value => $"{value}%",

                TextSize = 16,
                LabelsPaint = new SolidColorPaint(SKColor.Parse("#dcdcde")),
                SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#444444"))
                {
                    StrokeThickness = 1
                }
            }
        };

        //RAM
        private float? _ramLoad;

        public float? RamLoad
        {
            get => _ramLoad;
            set
            {
                _ramLoad = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(RamLoad)));
            }
        }

        private readonly ObservableCollection<double> _ramHistory = new();
        public ISeries[] RamSeries { get; set; }

        public Axis[] RamXAxes { get; set; } =
        {
            new Axis
            {
                MinLimit = 0,
                MaxLimit = 59,
                MinStep = 10,
                Labeler = value => $"{value}s",

                LabelsPaint = null,
                SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#444444"))
                {
                    StrokeThickness = 1
                }
            }
        };

        public Axis[] RamYAxes { get; set; } =
        {
            new Axis
            {
                MinLimit = 0,
                MaxLimit = 100,
                MinStep = 25,
                Labeler = value => $"{value}%",

                TextSize = 16,
                LabelsPaint = new SolidColorPaint(SKColor.Parse("#dcdcde")),
                SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#444444"))
                {
                    StrokeThickness = 1
                }
            }
        };

        //Nätverk
        private float? _downloadSpeed;
        private float? _uploadSpeed;

        private readonly ObservableCollection<double> _downloadHistory = new();
        private readonly ObservableCollection<double> _uploadHistory = new();

        public ISeries[] NetworkSeries { get; set; }

        public float? DownloadSpeed
        {
            get => _downloadSpeed;
            set
            {
                _downloadSpeed = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DownloadSpeed)));
            }
        }

        public float? UploadSpeed
        {
            get => _uploadSpeed;
            set
            {
                _uploadSpeed = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(UploadSpeed)));
            }
        }

        public Axis[] NetworkYAxes { get; set; } =
        {
            new Axis
            {
                MinLimit = 0,
                Labeler = value => $"{value:0.##} Mbps",

                TextSize = 16,
                LabelsPaint = new SolidColorPaint(SKColor.Parse("#dcdcde")),
                SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#444444"))
                {
                    StrokeThickness = 1
                }
            }
        };

        public Axis[] NetworkXAxes { get; set; } =
        {
            new Axis
            {
                MinLimit = 0,
                MaxLimit = 59,
                MinStep = 10,
                Labeler = value => $"{value}s",

                LabelsPaint = null,
                SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#444444"))
                {
                    StrokeThickness = 1
                }
            }
        };

        public event PropertyChangedEventHandler? PropertyChanged;


        public MainViewModel()
        {
            _hardwareService = new HardwareService();
            
            CpuLoad = _hardwareService.GetCpuLoad();
            GpuLoad = _hardwareService.GetGpuLoad();
            RamLoad = _hardwareService.GetRamLoad();

            CpuSeries = new ISeries[]
            {
                new LineSeries<double>
                {
                    Name = "CPU Usage",
                    Values = _cpuHistory,
                    GeometrySize = 0,
                    LineSmoothness = 0,

                    Stroke = new SolidColorPaint(SKColor.Parse("#fcba03"))
                    {
                        StrokeThickness = 2
                    },
                    Fill = new SolidColorPaint(SKColor.Parse("#fcba03").WithAlpha(40))
                }
            };

            GpuSeries = new ISeries[]
            {
                new LineSeries<double>
                {
                    Name = "GPU Usage",
                    Values = _gpuHistory,
                    GeometrySize = 0,
                    LineSmoothness = 0,

                    Stroke = new SolidColorPaint(SKColor.Parse("#fcba03"))
                    {
                        StrokeThickness = 2
                    },
                    Fill = new SolidColorPaint(SKColor.Parse("#fcba03").WithAlpha(40))
                }
            };

            RamSeries = new ISeries[]
            {
                new LineSeries<double>
                {
                    Name = "GPU Usage",
                    Values = _ramHistory,
                    GeometrySize = 0,
                    LineSmoothness = 0,

                    Stroke = new SolidColorPaint(SKColor.Parse("#fcba03"))
                    {
                        StrokeThickness = 2
                    },
                    Fill = new SolidColorPaint(SKColor.Parse("#fcba03").WithAlpha(40))
                }
            };

            NetworkSeries = new ISeries[]
            {
                new LineSeries<double>
                {
                    Name = "Download",
                    Values = _downloadHistory,
                    GeometrySize = 2,
                    LineSmoothness = 0,

                    Stroke = new SolidColorPaint(SKColor.Parse("#fcba03"))
                    {
                        StrokeThickness = 2
                    },
                    Fill = new SolidColorPaint(SKColor.Parse("#fcba03").WithAlpha(40))
                },

                new LineSeries<double>
                {
                    Name = "Upload",
                    Values = _uploadHistory,
                    GeometrySize = 2,
                    LineSmoothness = 0, 

                    Stroke = new SolidColorPaint(SKColor.Parse("#00a4d6"))
                    {
                        StrokeThickness = 2
                    },
                    Fill = new SolidColorPaint(SKColor.Parse("#00b2e8").WithAlpha(40))
                }
            };
             

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += UpdateHardware;
            _timer.Start();
        }

        private void UpdateHardware(object? sender, EventArgs e)
        {
            CpuLoad = _hardwareService.GetCpuLoad();
            GpuLoad = _hardwareService.GetGpuLoad();
            RamLoad = _hardwareService.GetRamLoad();

            var network = _hardwareService.GetNetworkSpeed();
            DownloadSpeed = network.Download;
            UploadSpeed = network.Upload;

            if (CpuLoad.HasValue)
            {
                _cpuHistory.Add(CpuLoad.Value);

                if(_cpuHistory.Count > 60)
                {
                    _cpuHistory.RemoveAt(0);
                }
            }

            if (GpuLoad.HasValue)
            {
                _gpuHistory.Add(GpuLoad ?? 0);

                if (_gpuHistory.Count > 60)
                {
                    _gpuHistory.RemoveAt(0);
                }
            }

            if (RamLoad.HasValue)
            {
                _ramHistory.Add(RamLoad ?? 0);

                if (_ramHistory.Count > 60)
                {
                    _ramHistory.RemoveAt(0);
                }
            }

            if (DownloadSpeed.HasValue)
            {
                _downloadHistory.Add(DownloadSpeed.Value);

                if(_downloadHistory.Count > 60)
                {
                    _downloadHistory.RemoveAt(0);
                }
            }

            if (UploadSpeed.HasValue)
            {
                _uploadHistory.Add(UploadSpeed.Value);

                if(_uploadHistory.Count > 60)
                {
                    _uploadHistory.RemoveAt(0);
                }
            }
            

        }
    }
}
