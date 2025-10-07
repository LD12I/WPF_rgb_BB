using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using WPF_rgb_BB.Model;

namespace WPF_rgb_BB.ViewModel
{
    public class ColorPickerViewModel : ViewModelBase
    {
        public int _red;
        public int _green;
        public int _blue;


        private ColorPickerModel _colorPicker;

        public int Red { get { return _red; }
            set
            {
                if (_red != value)
                {
                    _red = value;
                    OnPropertyChanged(nameof(Red));
                }
            }
        }

        public int Green
        {
            get { return _green; }
            set
            {
                if (_green != value)
                {
                    _green = value;
                    OnPropertyChanged(nameof(Green));
                }
            }
        }

        public int Blue
        {
            get { return _blue; }
            set
            {
                if (_blue != value)
                {
                    _blue = value;
                    OnPropertyChanged(nameof(Blue));
                }
            }
        }



        public string _color;

        public string _text;



        public string ButtonColor
        {
            get
            {
                return _color;
            }
            set
            {
                if (_color != value)
                {
                    _color = value;
                    OnPropertyChanged(nameof(ButtonColor));
                }
            }
        }
        public string ButtonText { get
            {
                return _text;
            }
            set
            {
                if (_text != value)
                {
                    _text = value;
                    OnPropertyChanged(nameof(ButtonText));
                }
            }
        }

        public RelayCommand PickColorCommand{get; private set; }

        public RelayCommand<string> manucommand { get; private set; }


        public event EventHandler? ExitEvent;
        public event EventHandler? SaveEvent;
        public event EventHandler? LoadEvent;

        public ColorPickerViewModel(ColorPickerModel model)
        {
            _colorPicker = model;
            PickColorCommand = new RelayCommand(pickColor);
            manucommand = new RelayCommand<string>(ManuOptions);
            _colorPicker.ColorChanged += OncolorChange;
        }

        private void OncolorChange(object? sender, ColorEventArgs e)
        {
            Red = e.Red;
            Green = e.Green;
            Blue = e.Blue;
            ButtonText = e.HexCode;
            ButtonColor = e.HexCode;
        }

        private void ManuOptions(string? option)
        {
            switch (option)
            {
                case "RESET":
                    _colorPicker.ResetColors();
                    break;
                case "SAVE":
                    SaveEvent!.Invoke(this, new EventArgs());
                    break;
                case "LOAD":
                    LoadEvent!.Invoke(this, new EventArgs());
                    break;
                case "EXIT":
                    ExitEvent!.Invoke(this, new EventArgs());
                    break;
                default:
                    break;
            }
        }


        private void pickColor()
        {
            _colorPicker.ChangeColorValues(Red, Green, Blue);
        }
    }
}
