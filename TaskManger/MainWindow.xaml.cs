using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;

namespace TaskManger
{
    public partial class MainWindow : Window
    {
        List<Tasks> activeTasks = new List<Tasks>
        {

        };
        List<Tasks> finishedTasks = new List<Tasks>
        {

        };
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new WelcomePage());
        }

    }
}