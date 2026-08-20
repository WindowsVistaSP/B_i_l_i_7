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
using System.Threading;
using System.IO;
using System.IO.IsolatedStorage;
using System.ComponentModel;

namespace Bilibili7
{
    public partial class MainPage : PhoneApplicationPage
    {
        // 构造函数
        public MainPage()
        {
            InitializeComponent();
            this.Loaded += new RoutedEventHandler(MainPage_Loaded);
        }



        private List<string[]> Hot_Video_List = new List<string[]>();
        private List<string[]> Search_Video_List = new List<string[]>();
        private Random randomGenerator = new Random();
        private bool Is_redreashing = false;
        private bool Is_searshing = false;
        private bool Is_First_Load = true;
        private int Searshing_page = 0;
        private string Searshing_keyword = "";

        private void MainPage_Loaded(object sender, RoutedEventArgs e)
        {
            //if ((Is_First_Load))
            //{
            //}
            progressOverlay1.Hide();
            progressOverlay2.Hide();

            while (NavigationService.CanGoBack)
            {
                NavigationService.RemoveBackEntry();
            }
            if ((!Is_searshing) && (Is_First_Load))
            {
                roundButton3.IsEnabled = false;
                roundButton4.IsEnabled = false;
                roundButton5.IsEnabled = false;
            }
            if ((!Is_redreashing) && (Is_First_Load))
            {
                Is_First_Load = false;
                //Get_Hot_Video(1);
                Get_Hot_Video(randomGenerator.Next(1, 24));
            }
        }

        private void Get_Hot_Video(int page)
        {
            var worker = new BackgroundWorker();

            worker.DoWork += (s, e) =>
            {
                e.Result = Model.Hot_Video_Models.Get_Hot_Video(page);
            };

            worker.RunWorkerCompleted += (s, e) =>
            {

                var hotVideoList = e.Result as List<string[]>;

                Hot_Video_List = hotVideoList;

                for (int i = 0; i < 20; i++)
                {
                    AddItemToListBox(hotVideoList[i][1], hotVideoList[i][5], hotVideoList[i][4], hotVideoList[i][3], hotVideoList[i][2], i, false);
                }

                phoneTextBox1.Hint = hotVideoList[0][1];

                roundButton4.IsEnabled = true;
                roundButton1.IsEnabled = true;
                Is_redreashing = false;
                progressOverlay1.Hide();
            };
            progressOverlay1.Show();
            Is_redreashing = true;
            roundButton1.IsEnabled = false;
            listBox1.Items.Clear();

            worker.RunWorkerAsync();

        }

        private void Get_Search_Video(string keyword, int page)
        {
            var worker = new BackgroundWorker();

            worker.DoWork += (s, e) =>
            {
                e.Result = Model.Search_Video_Models.Get_Search_Video(keyword, page, "B");
            };

            worker.RunWorkerCompleted += (s, e) =>
            {
                var searchVideoList = e.Result as List<string[]>;

                Search_Video_List = searchVideoList;
                for (int i = 0; i < 20; i++)
                {
                    AddItemToListBox(searchVideoList[i][1], searchVideoList[i][5], searchVideoList[i][4], searchVideoList[i][3], searchVideoList[i][2], i, true);
                }
                phoneTextBox1.Text = keyword;

                roundButton4.IsEnabled = true;

                if (page > 1)
                {
                    roundButton5.IsEnabled = true;
                }
                else
                {
                    roundButton5.IsEnabled = false;
                }
                if (page < 50)
                {
                    roundButton3.IsEnabled = true;
                }
                else
                {
                    roundButton3.IsEnabled = false;
                }
                Is_searshing = false;
                progressOverlay2.Hide();
            };
            progressOverlay2.Show();
            Searshing_page = page;
            Searshing_keyword = keyword;
            Is_searshing = true;
            roundButton3.IsEnabled = false;
            roundButton4.IsEnabled = false;
            roundButton5.IsEnabled = false;
            listBox2.Items.Clear();

            worker.RunWorkerAsync();
        }

        private void roundButton2_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new Uri("/AboutPage.xaml", UriKind.Relative));
        }

        private void roundButton5_Click(object sender, RoutedEventArgs e)
        {
            this.Focus();
            if ((!Is_searshing) && (Searshing_page > 1))
            {
                Get_Search_Video(Searshing_keyword, Searshing_page - 1);
                Searshing_page--;
            }
        }

        private void roundButton3_Click(object sender, RoutedEventArgs e)
        {
            this.Focus();
            if ((!Is_searshing) && (Searshing_page < 50))
            {
                Get_Search_Video(Searshing_keyword, Searshing_page + 1);
                Searshing_page++;
            }
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new Uri("/VideoInfoPage.xaml", UriKind.Relative));
        }

        private void button2_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new Uri("/VideoPlayerPage.xaml", UriKind.Relative));
        }

        private void roundButton1_Click(object sender, RoutedEventArgs e)
        {
            this.Focus();
            if (!Is_redreashing)
            {
                Get_Hot_Video(randomGenerator.Next(1, 24));
            }
        }

        private void roundButton4_Click(object sender, RoutedEventArgs e)
        {
            this.Focus();
            if (!Is_searshing)
            {
                string keyword_temp = "";
                if ((phoneTextBox1.Text == "") && (phoneTextBox1.Hint == ""))
                {
                    MessageBox.Show("不能为空");
                }
                else
                {
                    if (phoneTextBox1.Text == "")
                    {
                        keyword_temp = phoneTextBox1.Hint;
                    }
                    else
                    {
                        keyword_temp = phoneTextBox1.Text;
                    }

                    Get_Search_Video(keyword_temp, 1);
                }
            }
        }

        private void phoneTextBox1_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void AddItemToListBox(string title, string name, string view, string date, string pic_url, int num, bool Is_search_box)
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
                //image1.Source = new BitmapImage(new Uri(pic_url, UriKind.Absolute));

                if (Helper.Download_Pic.Is_enabled)
                {
                    System.Threading.ThreadPool.QueueUserWorkItem((state) =>
                    {
                        Helper.Download_Pic.Download(image1, pic_url);
                    });
                }
                else
                {
                    using (IsolatedStorageFile isoStore = IsolatedStorageFile.GetUserStoreForApplication())
                    {
                        string type = "";
                        if (Is_search_box)
                        {
                            type = "B";
                        }
                        else
                        {
                            type = "A";
                        }
                        string filePath = Helper.Download_File.Make_Path(type, num);
                        if (isoStore.FileExists(filePath))
                        {
                            using (IsolatedStorageFileStream fileStream = new IsolatedStorageFileStream(
                                filePath, FileMode.Open, isoStore))
                            {
                                BitmapImage bitmap = new BitmapImage();
                                bitmap.SetSource(fileStream);
                                image1.Source = bitmap;
                            }
                        }
                    }
                }
                grid.Children.Add(image1);

                TextBlock textBlock1 = new TextBlock();
                textBlock1.Text = title;
                textBlock1.Height = 71;
                textBlock1.Width = 229;
                textBlock1.Foreground = new SolidColorBrush(Colors.White);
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
                image4.Source = new BitmapImage(new Uri("/Bilibili7;component/images/up_num_l.png", UriKind.Relative));
                Grid.SetColumn(image4, 1);
                grid.Children.Add(image4);

                TextBlock textBlock4 = new TextBlock();
                textBlock4.Text = name;
                textBlock4.FontSize = 15;
                textBlock4.Foreground = new SolidColorBrush(Colors.White);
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
                image2.Source = new BitmapImage(new Uri("/Bilibili7;component/images/played_num_l.png", UriKind.Relative));
                Grid.SetColumn(image2, 1);
                grid.Children.Add(image2);

                TextBlock textBlock2 = new TextBlock();

                textBlock2.Text = Helper.Format_Convert.View_Num(view);
                textBlock2.FontSize = 15;
                textBlock2.Foreground = new SolidColorBrush(Colors.White);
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
                image3.Source = new BitmapImage(new Uri("/Bilibili7;component/images/date_num_l.png", UriKind.Relative));
                Grid.SetColumn(image3, 1);
                grid.Children.Add(image3);

                TextBlock textBlock3 = new TextBlock();
                textBlock3.Text = Helper.Format_Convert.Short_Date(date);
                textBlock3.FontSize = 15;
                textBlock3.Foreground = new SolidColorBrush(Colors.White);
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

                if (Is_search_box)
                {
                    listBox2.Items.Add(listBoxItem);
                }
                else
                {
                    listBox1.Items.Add(listBoxItem);
                }
            });
        }

        private void listBox1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.NavigationService.Navigate(new Uri("/VideoInfoPage.xaml?aid=" + Hot_Video_List[listBox1.SelectedIndex][0], UriKind.Relative));
        }

        private void listBox2_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.NavigationService.Navigate(new Uri("/VideoInfoPage.xaml?bvid=" + Search_Video_List[listBox2.SelectedIndex][0], UriKind.Relative));
        }


    }
}