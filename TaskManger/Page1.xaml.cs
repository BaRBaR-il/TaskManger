using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TaskManger
{
    public partial class Page1 : Page
    {
        List<Tasks> activeTasks = new List<Tasks>();
        List<Tasks> finishedTasks = new List<Tasks>();

        public Page1(string tb)
        {
            InitializeComponent();
            Title.Text= " מנהל המשימות של "+tb;
        }

        private void ShowCalander(object sender, TextChangedEventArgs e)
        {
            if (newTaskTextBox.Text.Length > 0)
                taskCalander.Visibility = Visibility.Visible;
            else
                taskCalander.Visibility = Visibility.Collapsed;
        }

        private void AddButtonClick(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(newTaskTextBox.Text))
            {
                newTaskBoder.BorderBrush = Brushes.White;
                Tasks newTask = new Tasks();
                newTask.Name = newTaskTextBox.Text;

                if (priorityComboBox.SelectedItem == null)
                    newTask.Priorty = "גבוהה"; // ברירת מחדל
                else if (priorityComboBox.SelectedItem is ComboBoxItem selectedPriority)
                {
                    newTask.Priorty = selectedPriority.Content.ToString();
                }

                // בדיקת תאריך מתוך לוח השנה
                if (taskCalander.SelectedDate.HasValue)
                {
                    newTask.Date = taskCalander.SelectedDate.Value;
                }
                else
                {
                    newTask.Date = DateTime.Now; // ברירת מחדל
                }

                // הוספת המשימה לרשימה
                activeTasks.Add(newTask);
                taskListPanel.ItemsSource = null;
                taskListPanel.ItemsSource = activeTasks;

                // איפוס פקדים
                newTaskTextBox.Clear();
                taskCalander.SelectedDate = null;
                priorityComboBox.SelectedItem = null;
            }
            else
            {
                newTaskBoder.BorderBrush = Brushes.Red;
            }
        }

        private void TaskCheckBoxChecked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox clickedCheckBox && clickedCheckBox.DataContext is Tasks selectedTask)
            {
                if (activeTasks.Remove(selectedTask))
                {
                    finishedTasks.Add(selectedTask);
                    taskListPanel.ItemsSource = null;
                    taskListPanel.ItemsSource = activeTasks;
                }
            }
        }

        private void FinishedTasksClicked(object sender, RoutedEventArgs e)
        {
            taskListPanel.ItemsSource = null;
            taskListPanel.ItemsSource = finishedTasks;
        }

        private void ActiveTasksClicked(object sender, RoutedEventArgs e)
        {
            taskListPanel.ItemsSource = null;
            taskListPanel.ItemsSource = activeTasks;
        }
    }
}
