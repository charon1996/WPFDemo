using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MVVMDemo.ViewModel;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;

namespace MVVMDemo.ViewModel
{
    partial class MainWindowViewModel : ObservableRecipient, IRecipient<PropertyChangedMessage<string>>
    {
        public StudentFormViewModel StudentFormViewModel { get; } = new StudentFormViewModel() { IsActive = true };
        public StudentListViewModel StudentListViewModel { get; } = new StudentListViewModel() { IsActive = true };

        [ObservableProperty]
        private string _information;

        public MainWindowViewModel()
        {
            IsActive = true;
        }

        public void Receive(PropertyChangedMessage<string> message)
        {
            if (message.Sender is StudentFormViewModel vm) {
                Information = vm.SqlQuery;
            }
           
        }
    }
}
