using Microsoft.Win32;
using System.Configuration;
using System.Data;
using System.Windows;
using WPF_rgb_BB.Model;
using WPF_rgb_BB.Persistence;
using WPF_rgb_BB.ViewModel;

namespace WPF_rgb_BB
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private MainWindow _mw;
        private ColorPickerModel _cpm;
        private ColorPickerViewModel _cpvm;
        private IDataAccess _da;

        App()
        {
            Startup += App_Startup;
        }

        private void App_Startup(object sender, StartupEventArgs e)
        {
            _da = new TextDataAccess();
            _cpm = new ColorPickerModel(_da);
            _cpvm = new ColorPickerViewModel(_cpm);
            _mw = new MainWindow();
            _cpvm.ExitEvent += _cpvm_ExitEvent;
            _cpvm.LoadEvent += OnLoad;
            _cpvm.SaveEvent += Onsave;
            _mw.DataContext = _cpvm;
            _mw.Show();
        }

        private async void OnLoad(object? sender, EventArgs e)
        {
            try
            {
                OpenFileDialog of = new OpenFileDialog();
                of.Filter = "txt files (*txt)|*.txt";
                if (of.ShowDialog() == true)
                {
                    await _cpm.Load(of.FileName);
                }

            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message, "Saving Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Onsave(object? sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "txt files (*txt)|*.txt";
                if(saveFileDialog.ShowDialog() == true)
                {
                    _cpm.Save(saveFileDialog.FileName);
                }
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message, "Saving Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void _cpvm_ExitEvent(object? sender, EventArgs e)
        {
            _mw.Close();
        }
    }

}
