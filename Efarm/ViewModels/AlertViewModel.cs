using Efarm.DTO.MemberModule;
using Efarm.DTO.Util;
using Efarm.Utility;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Efarm.ViewModels

{
    [QueryProperty("Text","Text")]
    public partial class AlertViewModel : BaseViewModel
    {

        [ObservableProperty]
        string? text;

      
    }
}
