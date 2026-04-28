using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using HandyControl.Data;
using MVVMDemo.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVVMDemo.ViewModel
{
    partial class StudentListViewModel:ObservableRecipient, IRecipient<Student>
    {
        public ObservableCollection<Student> Students { get; } = new();

        public int StudentCount => Students?.Count ?? 0;

        public StudentListViewModel()
        {
            Students.CollectionChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(StudentCount));
            };
        }


        [ObservableProperty]
        private bool allowAddNew;

        partial void OnAllowAddNewChanged(bool value)
        {
            WeakReferenceMessenger.Default.Send(new ValueChangedMessage<bool>(value));
        }

        public void Receive(Student message)
        {
            Students.Add(message);
        }
    }
}
