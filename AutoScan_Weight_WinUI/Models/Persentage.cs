using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoScan_Weight_WinUI.Models
{
    public partial class Persentage : ObservableObject
    {
        [ObservableProperty]
        private int all_Persen = 0;

        [ObservableProperty]
        private int use_Persen = 0;

        [ObservableProperty]
        private int borrow_Persen = 0;
    }
}
