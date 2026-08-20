using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.Phone.Controls;
using System.Windows.Navigation;

namespace Bilibili7
{
    public partial class VideoInfoPage : PhoneApplicationPage
    {
        public VideoInfoPage()
        {
            InitializeComponent();
            this.Loaded += new RoutedEventHandler(VideoInfoPage_Loaded);
        }

        private string[] Info_list = new string[] { };
        private bool Is_loaded = false;
        private List<string[]> Search_Video_List = new List<string[]>();

        private void VideoInfoPage_Loaded(object sender, RoutedEventArgs e)
        {

            if (Is_loaded)
            {
                roundButton3.IsEnabled = true;
            }
            else
            {
                roundButton3.IsEnabled = false;
            }
        }
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            string aid = "";
            string bvid = "";

            progressOverlay1.Hide();
            progressOverlay2.Hide();

            if (NavigationContext.QueryString.ContainsKey("bvid"))
            {
                bvid = System.Uri.UnescapeDataString(NavigationContext.QueryString["bvid"]);
            }
            else if (NavigationContext.QueryString.ContainsKey("aid"))
            {
                aid = System.Uri.UnescapeDataString(NavigationContext.QueryString["aid"]);
            }
            if (bvid != "")
            {
                progressOverlay1.Show();
                progressOverlay2.Show();
                System.Threading.ThreadPool.QueueUserWorkItem((state) =>
                {
                    Info_list = Bilibili7.Model.Video_Info_Models.Get_Video_Info(bvid, true);
                    Load_Info();
                });
            }
            else if (aid != "")
            {
                progressOverlay1.Show();
                progressOverlay2.Show();
                System.Threading.ThreadPool.QueueUserWorkItem((state) =>
                {
                    Info_list = Bilibili7.Model.Video_Info_Models.Get_Video_Info(aid, false);
                    Load_Info();
                });
            }
            else
            {
                MessageBox.Show("参数错误！");
            }
        }

        protected override void OnBackKeyPress(System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = true;

            this.NavigationService.Navigate(new Uri("/MainPage.xaml", UriKind.Relative));

            base.OnBackKeyPress(e);
        }

        private void Load_Info()
        {
            Deployment.Current.Dispatcher.BeginInvoke(() =>
               {
                   progressOverlay1.Hide();
               });
            Is_loaded = true;
            Load_Title(Info_list[2], Info_list[6], Info_list[5], Info_list[4], Info_list[3]);
            Get_Search_Video(Info_list[2]);
        }

        private void Get_Search_Video(string keyword)
        {
            System.Threading.ThreadPool.QueueUserWorkItem((state) =>
            {
                Deployment.Current.Dispatcher.BeginInvoke(() =>
                {
                    listBox1.Items.Clear();
                });

                Search_Video_List = Bilibili7.Model.Search_Video_Models.Get_Search_Video(keyword, 1, "C");
                Search_Video_List.RemoveAt(0);

                Deployment.Current.Dispatcher.BeginInvoke(() =>
                {
                    for (int i = 0; i < 19; i++)
                    {
                        AddItemToListBox(Search_Video_List[i][1], Search_Video_List[i][5], Search_Video_List[i][4], Search_Video_List[i][3], Search_Video_List[i][2]);
                        //Thread.Sleep(5);
                    }
                    progressOverlay2.Hide();
                });
            });
        }

        private void roundButton2_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new Uri("/MainPage.xaml", UriKind.Relative));
        }

        private void grid1_Tap(object sender, System.Windows.Input.GestureEventArgs e)
        {
            if (Is_loaded)
            {
                this.NavigationService.Navigate(new Uri("/VideoPlayerPage.xaml?cid=" + Info_list[1] + "&bvid=" + Info_list[0], UriKind.Relative));
            }
        }

        private void Load_Title(string title, string name, string view, string date, string pic_url)
        {
            Deployment.Current.Dispatcher.BeginInvoke(() =>
            {
                roundButton3.IsEnabled = true;
                textBlock1.Text = title;
                textBlock2.Text = Bilibili7.Helper.Format_Convert.View_Num(view);
                textBlock3.Text = Bilibili7.Helper.Format_Convert.Long_Date(date);
                textBlock4.Text = name;
                Bilibili7.Helper.Download_Pic.Download(image1, pic_url);
            });
        }

        private void AddItemToListBox(string title, string name, string view, string date, string pic_url)
        {
            Deployment.Current.Dispatcher.BeginInvoke(() =>
            {
                ListBoxItem listBoxItem = new ListBoxItem();

                Grid grid = new Grid();
                grid.Width = 410;
                grid.Height = 150;

                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                Image image1 = new Image();
                image1.Height = 138;
                image1.Width = 163;
                image1.HorizontalAlignment = HorizontalAlignment.Left;
                image1.VerticalAlignment = VerticalAlignment.Top;
                image1.Margin = new Thickness(6, 6, 0, 0);
                image1.Stretch = Stretch.Fill;
                Grid.SetColumn(image1, 1);
                grid.Children.Add(image1);
                Bilibili7.Helper.Download_Pic.Download(image1, pic_url);

                TextBlock textBlock1 = new TextBlock();
                textBlock1.Text = title;
                textBlock1.Height = 71;
                textBlock1.Width = 229;
                textBlock1.HorizontalAlignment = HorizontalAlignment.Left;
                textBlock1.VerticalAlignment = VerticalAlignment.Top;
                textBlock1.Margin = new Thickness(175, 6, 0, 0);
                textBlock1.TextTrimming = TextTrimming.WordEllipsis;
                textBlock1.TextWrapping = TextWrapping.Wrap;
                Grid.SetColumn(textBlock1, 1);
                grid.Children.Add(textBlock1);

                Image image4 = new Image();
                image4.Height = 26;
                image4.Width = 26;
                image4.HorizontalAlignment = HorizontalAlignment.Left;
                image4.VerticalAlignment = VerticalAlignment.Top;
                image4.Margin = new Thickness(175, 83, 0, 0);
                image4.Stretch = Stretch.Fill;
                image4.Source = new BitmapImage(new Uri("/Bilibili7;component/images/up_num.png", UriKind.Relative));
                Grid.SetColumn(image4, 1);
                grid.Children.Add(image4);

                TextBlock textBlock4 = new TextBlock();
                textBlock4.Text = name;
                textBlock4.FontSize = 15;
                textBlock4.Foreground = new SolidColorBrush(Color.FromArgb(255, 0x7D, 0x7D, 0x7D));
                textBlock4.Height = 21;
                textBlock4.Width = 197;
                textBlock4.HorizontalAlignment = HorizontalAlignment.Left;
                textBlock4.VerticalAlignment = VerticalAlignment.Top;
                textBlock4.Margin = new Thickness(207, 86, 0, 0);
                textBlock4.TextTrimming = TextTrimming.WordEllipsis;
                Grid.SetColumn(textBlock4, 1);
                grid.Children.Add(textBlock4);

                Image image2 = new Image();
                image2.Height = 26;
                image2.Width = 26;
                image2.HorizontalAlignment = HorizontalAlignment.Left;
                image2.VerticalAlignment = VerticalAlignment.Top;
                image2.Margin = new Thickness(175, 112, 0, 0);
                image2.Stretch = Stretch.Fill;
                image2.Source = new BitmapImage(new Uri("/Bilibili7;component/images/played_num.png", UriKind.Relative));
                Grid.SetColumn(image2, 1);
                grid.Children.Add(image2);

                TextBlock textBlock2 = new TextBlock();
                textBlock2.Text = Bilibili7.Helper.Format_Convert.View_Num(view);
                textBlock2.FontSize = 15;
                textBlock2.Foreground = new SolidColorBrush(Color.FromArgb(255, 0x7D, 0x7D, 0x7D));
                textBlock2.Height = 21;
                textBlock2.Width = 54;
                textBlock2.HorizontalAlignment = HorizontalAlignment.Left;
                textBlock2.VerticalAlignment = VerticalAlignment.Top;
                textBlock2.Margin = new Thickness(207, 115, 0, 0);
                Grid.SetColumn(textBlock2, 1);
                grid.Children.Add(textBlock2);

                Image image3 = new Image();
                image3.Height = 26;
                image3.Width = 26;
                image3.HorizontalAlignment = HorizontalAlignment.Left;
                image3.VerticalAlignment = VerticalAlignment.Top;
                image3.Margin = new Thickness(267, 112, 0, 0);
                image3.Stretch = Stretch.Fill;
                image3.Source = new BitmapImage(new Uri("/Bilibili7;component/images/date_num.png", UriKind.Relative));
                Grid.SetColumn(image3, 1);
                grid.Children.Add(image3);

                TextBlock textBlock3 = new TextBlock();
                textBlock3.Text = Bilibili7.Helper.Format_Convert.Short_Date(date);
                textBlock3.FontSize = 15;
                textBlock3.Foreground = new SolidColorBrush(Color.FromArgb(255, 0x7D, 0x7D, 0x7D));
                textBlock3.Height = 21;
                textBlock3.Width = 105;
                textBlock3.HorizontalAlignment = HorizontalAlignment.Left;
                textBlock3.VerticalAlignment = VerticalAlignment.Top;
                textBlock3.Margin = new Thickness(299, 115, 0, 0);
                textBlock3.TextTrimming = TextTrimming.WordEllipsis;
                Grid.SetColumn(textBlock3, 1);
                grid.Children.Add(textBlock3);

                Image image5 = new Image();
                image5.Height = 48;
                image5.Width = 48;
                image5.HorizontalAlignment = HorizontalAlignment.Left;
                image5.VerticalAlignment = VerticalAlignment.Top;
                image5.Margin = new Thickness(64, 53, 0, 0);
                image5.Stretch = Stretch.Fill;
                image5.Source = new BitmapImage(new Uri("/Bilibili7;component/images/big_play.png", UriKind.Relative));
                Grid.SetColumn(image5, 1);
                grid.Children.Add(image5);

                listBoxItem.Content = grid;
                listBox1.Items.Add(listBoxItem);
            });
        }

        private void listBox1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.NavigationService.Navigate(new Uri("/VideoInfoPage.xaml?bvid=" + Search_Video_List[listBox1.SelectedIndex][0], UriKind.Relative));
        }

        private void roundButton3_Click(object sender, RoutedEventArgs e)
        {
            if (Is_loaded)
            {
                this.NavigationService.Navigate(new Uri("/VideoPlayerPage.xaml?cid=" + Info_list[1] + "&bvid=" + Info_list[0], UriKind.Relative));
            }
        }
    }
}