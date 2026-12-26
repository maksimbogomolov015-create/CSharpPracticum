using System;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using WorkshopAttendance.Data;
using WorkshopAttendance.Models;

namespace WorkshopAttendance
{
    public partial class MainWindow : Window
    {
        private readonly SessionUser _user;
        private bool _loading;
        private bool _dark;
        private ListSortDirection _sortDirection=ListSortDirection.Descending;
        private string _sortColumn="Дата";

        public MainWindow(SessionUser user)
        {
            InitializeComponent(); _user=user;
            WelcomeText.Text=user.DisplayName+"  ·  "+user.Role;
            if(user.Role=="Пользователь") { EmployeesTab.Visibility=Visibility.Collapsed; AddAttendanceButton.Visibility=Visibility.Collapsed; }
            if(user.Role=="Механик") EmployeesTab.Visibility=Visibility.Collapsed;
            ThemeBox.SelectedIndex=0;
            LoadData();
        }
        private string SelectedStatus()
        {
            var item=StatusBox.SelectedItem as ComboBoxItem;
            return item==null ? "Все" : item.Content.ToString();
        }
        private void LoadData()
        {
            try
            {
                _loading=true;
                AttendanceGrid.ItemsSource=Db.Attendance(_user,SearchBox.Text,SelectedStatus(),FromDate.SelectedDate,ToDate.SelectedDate).DefaultView;
                CountText.Text="Записей: "+AttendanceGrid.Items.Count;
                if(_user.Role=="Администратор") EmployeesGrid.ItemsSource=Db.Employees().DefaultView;
            }
            catch(Exception ex) { MessageBox.Show("Ошибка загрузки данных:\n"+ex.Message,"База данных",MessageBoxButton.OK,MessageBoxImage.Error); }
            finally { _loading=false; }
        }
        private void Filter_Changed(object sender, RoutedEventArgs e) { if(!_loading && IsLoaded) LoadData(); }
        private void ResetFilters_Click(object sender, RoutedEventArgs e) { SearchBox.Text=""; StatusBox.SelectedIndex=0; FromDate.SelectedDate=null; ToDate.SelectedDate=null; LoadData(); }
        private void AddAttendance_Click(object sender, RoutedEventArgs e)
        {
            var win=new AttendanceDialog(); win.Owner=this;
            if(win.ShowDialog()==true)
            {
                try { Db.AddAttendance(win.EmployeeId,win.WorkDate,win.TimeIn,win.TimeOut,win.Status,win.Note,_user.UserId); LoadData(); }
                catch(Exception ex) { MessageBox.Show(ex.Message,"Не удалось сохранить"); }
            }
        }
        private void AddEmployee_Click(object sender, RoutedEventArgs e)
        {
            if(String.IsNullOrWhiteSpace(LastNameBox.Text)||String.IsNullOrWhiteSpace(FirstNameBox.Text)||String.IsNullOrWhiteSpace(PositionBox.Text))
            { MessageBox.Show("Заполните фамилию, имя и должность."); return; }
            try { Db.AddEmployee(LastNameBox.Text.Trim(),FirstNameBox.Text.Trim(),MiddleNameBox.Text.Trim(),PositionBox.Text.Trim(),PhoneBox.Text.Trim());
                LastNameBox.Clear(); FirstNameBox.Clear(); MiddleNameBox.Clear(); PositionBox.Clear(); PhoneBox.Clear(); LoadData(); }
            catch(Exception ex) { MessageBox.Show(ex.Message,"Ошибка"); }
        }
        private void AttendanceGrid_Sorting(object sender, DataGridSortingEventArgs e)
        {
            e.Handled=true;
            var view=AttendanceGrid.ItemsSource as DataView; if(view==null)return;
            if(_sortColumn==e.Column.SortMemberPath) _sortDirection=_sortDirection==ListSortDirection.Ascending?ListSortDirection.Descending:ListSortDirection.Ascending;
            else { _sortColumn=e.Column.SortMemberPath; _sortDirection=ListSortDirection.Ascending; }
            view.Sort="["+_sortColumn+"] "+(_sortDirection==ListSortDirection.Ascending?"ASC":"DESC");
            foreach(var col in AttendanceGrid.Columns) col.SortDirection=null;
            e.Column.SortDirection=_sortDirection;
        }
        private void ThemeBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(!IsLoaded || ThemeBox.SelectedIndex<0)return;
            _dark=ThemeBox.SelectedIndex==1;
            Application.Current.Resources["WindowBrush"]=Brush(_dark?"#FF20252B":"#FFF4F5F7");
            Application.Current.Resources["PanelBrush"]=Brush(_dark?"#FF2B323A":"#FFFFFFFF");
            Application.Current.Resources["TextBrush"]=Brush(_dark?"#FFF0F2F4":"#FF20242A");
            Application.Current.Resources["MutedBrush"]=Brush(_dark?"#FFB0BAC5":"#FF697386");
            Application.Current.Resources["AccentBrush"]=Brush(_dark?"#FF527FA9":"#FF315D8A");
            Background=(Brush)Application.Current.Resources["WindowBrush"];
        }
        private SolidColorBrush Brush(string color) { return new SolidColorBrush((Color)ColorConverter.ConvertFromString(color)); }
        private void Logout_Click(object sender, RoutedEventArgs e) { new LoginWindow().Show(); Close(); }
    }

    public class AttendanceDialog : Window
    {
        private ComboBox _employee=new ComboBox { Margin=new Thickness(3), MinWidth=250 };
        private DatePicker _date=new DatePicker { SelectedDate=DateTime.Today, Margin=new Thickness(3) };
        private TextBox _in=new TextBox { Text=DateTime.Now.ToString("HH:mm"), Margin=new Thickness(3) };
        private TextBox _out=new TextBox { Margin=new Thickness(3) };
        private ComboBox _status=new ComboBox { Margin=new Thickness(3) };
        private TextBox _note=new TextBox { Margin=new Thickness(3) };
        public int EmployeeId { get; private set; }
        public DateTime WorkDate { get; private set; }
        public TimeSpan? TimeIn { get; private set; }
        public TimeSpan? TimeOut { get; private set; }
        public string Status { get; private set; }
        public string Note { get; private set; }
        public AttendanceDialog()
        {
            Title="Новая отметка"; Width=430; Height=440; WindowStartupLocation=WindowStartupLocation.CenterOwner; ResizeMode=ResizeMode.NoResize;
            var root=new StackPanel { Margin=new Thickness(18) };
            Add(root,"Сотрудник",_employee); Add(root,"Дата",_date); Add(root,"Время прихода (ЧЧ:ММ)",_in); Add(root,"Время ухода (необязательно)",_out);
            _status.Items.Add("Присутствует"); _status.Items.Add("Опоздал"); _status.Items.Add("Отсутствует"); _status.SelectedIndex=0; Add(root,"Статус",_status); Add(root,"Примечание",_note);
            var buttons=new StackPanel { Orientation=Orientation.Horizontal, HorizontalAlignment=HorizontalAlignment.Right };
            var ok=new Button { Content="Сохранить", Width=100 }; ok.Click+=Save; var cancel=new Button { Content="Отмена", Width=90, Background=new SolidColorBrush(Color.FromRgb(105,117,133)) }; cancel.Click+=(s,e)=>DialogResult=false;
            buttons.Children.Add(ok); buttons.Children.Add(cancel); root.Children.Add(buttons); Content=root;
            try { using(var c=Db.Open()) using(var cmd=new System.Data.SqlClient.SqlCommand("SELECT EmployeeId,LastName+' '+FirstName AS FullName FROM dbo.Employees WHERE IsActive=1 ORDER BY LastName",c)) using(var r=cmd.ExecuteReader()) while(r.Read()) _employee.Items.Add(new EmployeeChoice((int)r[0],r[1].ToString())); if(_employee.Items.Count>0)_employee.SelectedIndex=0; }
            catch(Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void Add(Panel p,string label,Control control) { p.Children.Add(new TextBlock { Text=label, Margin=new Thickness(3,5,3,0), Foreground=new SolidColorBrush(Color.FromRgb(75,83,94)) }); p.Children.Add(control); }
        private void Save(object sender,RoutedEventArgs e)
        {
            var choice=_employee.SelectedItem as EmployeeChoice; if(choice==null){MessageBox.Show("Нет активных сотрудников.");return;}
            DateTime d; if(!_date.SelectedDate.HasValue){MessageBox.Show("Укажите дату.");return;}
            TimeSpan t1,t2; TimeSpan? i=null,o=null;
            if(!String.IsNullOrWhiteSpace(_in.Text)){if(!TimeSpan.TryParseExact(_in.Text,"hh\\:mm",CultureInfo.InvariantCulture,out t1)){MessageBox.Show("Время прихода укажите как ЧЧ:ММ.");return;}i=t1;}
            if(!String.IsNullOrWhiteSpace(_out.Text)){if(!TimeSpan.TryParseExact(_out.Text,"hh\\:mm",CultureInfo.InvariantCulture,out t2)){MessageBox.Show("Время ухода укажите как ЧЧ:ММ.");return;}o=t2;}
            EmployeeId=choice.Id; WorkDate=_date.SelectedDate.Value; TimeIn=i; TimeOut=o; Status=_status.SelectedItem.ToString(); Note=_note.Text; DialogResult=true;
        }
        private class EmployeeChoice { public int Id; public string Name; public EmployeeChoice(int id,string name){Id=id;Name=name;} public override string ToString(){return Name;} }
    }
}
