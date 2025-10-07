using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPF_rgb_BB.Model;

namespace WPF_rgb_BB.Persistence
{
    public interface IDataAccess
    {
        Task<ColorEventArgs> Load(string path);

        Task Save(string path, ColorEventArgs colors);
    }
}
