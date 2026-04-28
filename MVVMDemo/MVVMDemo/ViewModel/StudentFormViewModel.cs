using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;
using MVVMDemo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace MVVMDemo.ViewModel
{
    partial class StudentFormViewModel: ObservableRecipient, IRecipient<ValueChangedMessage<bool>>
    {
        bool allowAddNew;

        [ObservableProperty]
        [NotifyPropertyChangedRecipients]
        private string name;

        [ObservableProperty]
        [NotifyPropertyChangedRecipients]
        public string _class;

        [ObservableProperty]
        [NotifyPropertyChangedRecipients]
        private string phone;

        public string SqlQuery =>
       $"INSERT INTO Students (Name, Class, Phone) VALUES ('{Name}', '{Class}', '{Phone}')";

        [RelayCommand(CanExecute =nameof(CanAddNew))]
        public void AddNew()
        {
            // 这里可以添加逻辑来处理添加学生的操作，例如将学生信息保存到数据库或集合中
            // 例如：
            // Student newStudent = new Student { Name = this.Name, Class = this.Class, Phone = this.Phone };
            // studentRepository.Add(newStudent);
            WeakReferenceMessenger.Default.Send<Student>(new Student(Name, Class, Phone));
            //WeakReferenceMessenger.Default.Send(new PropertyChangedMessage<string>(this, nameof(SqlQuery), SqlQuery, SqlQuery));
        }

        bool CanAddNew() => allowAddNew;

        public void Receive(ValueChangedMessage<bool> message)
        {
            allowAddNew = message.Value;
            AddNewCommand.NotifyCanExecuteChanged();
        }
    }
}
