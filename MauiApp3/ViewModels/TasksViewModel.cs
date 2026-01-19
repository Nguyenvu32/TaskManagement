using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp3.Models;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;

namespace MauiApp3.ViewModels
{
    public partial class TasksViewModel : ObservableObject
    {

        [ObservableProperty]
        private string newTaskTitle;

        [ObservableProperty]
        private ObservableCollection<TaskItem> tasks;

        [ObservableProperty]
        private TaskItem selectedTask;

        [ObservableProperty]
        private int totalCount;

        [ObservableProperty]
        private int completedCount;

        [ObservableProperty]
        private string summary;

        public TasksViewModel()
        {
            Tasks = new ObservableCollection<TaskItem>();
            Tasks.CollectionChanged += (s, e) => UpdateCounts();
        }

        private void Tasks_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach (TaskItem item in e.NewItems)
                    item.PropertyChanged += TaskItem_PropertyChanged;
            }

            if (e.OldItems != null)
            {
                foreach (TaskItem item in e.OldItems)
                    item.PropertyChanged -= TaskItem_PropertyChanged;
            }

            UpdateCounts();
        }

        private void TaskItem_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(TaskItem.IsCompleted))
                UpdateCounts();
        }

        [RelayCommand]
        private void AddTask()
        {
            if (!string.IsNullOrWhiteSpace(NewTaskTitle))
            {
                var task = new TaskItem { Title = NewTaskTitle };
                task.PropertyChanged += TaskItem_PropertyChanged;
                Tasks.Add(task);
                NewTaskTitle = string.Empty;
                UpdateCounts();
            }
        }
        [RelayCommand]
        private void DeleteTask(TaskItem task)
        {
            if (task != null && Tasks.Contains(task))
            {
                task.PropertyChanged -= TaskItem_PropertyChanged;
                Tasks.Remove(task);
                UpdateCounts();
            }
        }

        private void UpdateCounts()
        {
            var list = Tasks ?? new ObservableCollection<TaskItem>();
            TotalCount = list.Count;
            CompletedCount = list.Count(t => t.IsCompleted);
            Summary = $"{CompletedCount} of {TotalCount} completed";
        }
    }
}

