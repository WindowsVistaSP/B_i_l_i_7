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
using System.IO;
using System.IO.IsolatedStorage;
using System.Threading;
using Microsoft.Devices;
using System.ComponentModel;

namespace Bilibili7
{
    public partial class VideoPlayerPage : PhoneApplicationPage
    {
        public VideoPlayerPage()
        {
            InitializeComponent();
            this.Loaded += new RoutedEventHandler(VideoPlayerPage_Loaded);
        }


        private Random randomGenerator = new Random();
        //private List<TextBlock> Danmu_UI_list = new List<TextBlock>();
        private List<string[]> Danmu_Data_list = new List<string[]>();

        private string cid = "";
        private string bvid = "";
        private string url = "";

        private string danmu_text_temp = "";
        private int danmu_rgb_temp = 0;
        private int danmu_size_temp = 0;
        private string danmu_type_temp = "";

        private bool Is_show_bar = true;
        private bool Is_Play_Pause = true;
        private bool Is_Loaded = false;
        private bool Is_Draging = false;
        private bool Is_Show_Danmu = false;
        private int total_time = 0;
        private int total_time_ = 0;
        private int b_danmu_num = 0;
        private int t_danmu_num = 0;
        private int danmu_num = 0;

        private void VideoPlayerPage_Loaded(object sender, RoutedEventArgs e)
        {
            superslider1.IsEnabled = false;
            roundButton1.IsEnabled = false;
            roundButton1.ImageSource = new BitmapImage(new Uri("/Bilibili7;component/images/play.png", UriKind.Relative));
            roundButton2.IsEnabled = false;
            roundButton3.IsEnabled = false;
            textBlock1.Text = "正在获取视频链接";
            Thread th_refresh = new Thread(refresh);
            th_refresh.Start();
            //Thread th_danmu = new Thread(danmu);
            //th_danmu.Start();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if ((NavigationContext.QueryString.ContainsKey("cid")) && (NavigationContext.QueryString.ContainsKey("bvid")))
            {
                cid = System.Uri.UnescapeDataString(NavigationContext.QueryString["cid"]);
                bvid = System.Uri.UnescapeDataString(NavigationContext.QueryString["bvid"]);
                if ((cid != "") && (bvid != ""))
                {
                    System.Threading.ThreadPool.QueueUserWorkItem((state) =>
                    {
                        string[] list_temp = Model.Video_Player_Models.Get_Video_Player(bvid, cid);
                        if (list_temp[0] != "")
                        {
                            url = list_temp[0];

                            //System.Diagnostics.Debug.WriteLine(url);

                            try
                            {
                                Deployment.Current.Dispatcher.BeginInvoke(() =>
                                {
                                    textBlock1.Text = "正在下载视频中";
                                });

                                Helper.Download_File.Download(url);

                                Deployment.Current.Dispatcher.BeginInvoke(() =>
                                {
                                    textBlock1.Text = "正在下载弹幕中";
                                });

                                Danmu_Data_list = Model.Danmu_Models.Get_Danmu(cid);

                                Deployment.Current.Dispatcher.BeginInvoke(() =>
                                {
                                textBlock1.Text = "正在打开视频";

                                
                                    using (IsolatedStorageFile storage = IsolatedStorageFile.GetUserStoreForApplication())
                                    {
                                        if (storage.FileExists("temp.mp4"))
                                        {
                                            // 打开文件流
                                            using (IsolatedStorageFileStream fileStream = storage.OpenFile("temp.mp4", FileMode.Open, FileAccess.Read))
                                            {
                                                // 设置 MediaElement 的数据源
                                                mediaElement1.SetSource(fileStream);
                                                //mediaElement1.Play();
                                            }
                                        }
                                        else
                                        {
                                            Dispatcher.BeginInvoke(() =>
                                            {
                                                MessageBox.Show("加载失败6！");
                                                textBlock1.Text = "加载失败";
                                            });
                                        }
                                    }
                                });
                            }
                            catch(Exception ex)
                            {
                                Dispatcher.BeginInvoke(() =>
                                {
                                    MessageBox.Show("加载失败5！");
                                    textBlock1.Text = "加载失败";
                                    System.Diagnostics.Debug.WriteLine(ex.Message);
                                });
                            }
                        }
                        else
                        {
                            Dispatcher.BeginInvoke(() =>
                            {
                                MessageBox.Show("加载失败4！");
                                textBlock1.Text = "加载失败";
                            });
                        }
                    });
                }
                else
                {
                    Dispatcher.BeginInvoke(() =>
                    {
                        MessageBox.Show("加载失败3！");
                        textBlock1.Text = "加载失败";
                    });
                }
            }
            else
            {
                Dispatcher.BeginInvoke(() =>
                {
                    MessageBox.Show("加载失败2！");
                    textBlock1.Text = "加载失败";
                });
            }
        }

        private void rectangle2_Tap(object sender, System.Windows.Input.GestureEventArgs e)
        {
            //MessageBox.Show("TAP!!!");
            
        }

        private void roundButton4_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
            else
            {
                this.NavigationService.Navigate(new Uri("/MainPage.xaml", UriKind.Relative));
            }
        }

        private void mediaElement1_MediaOpened(object sender, RoutedEventArgs e)
        {
            roundButton1.ImageSource = new BitmapImage(new Uri("/Bilibili7;component/images/play.png", UriKind.Relative));
            Is_Loaded = true;
            mediaElement1.Pause();
            total_time = (int)mediaElement1.NaturalDuration.TimeSpan.TotalMilliseconds;
            total_time_ = (int)mediaElement1.NaturalDuration.TimeSpan.TotalSeconds;
            Deployment.Current.Dispatcher.BeginInvoke(() =>
            {
                superslider1.IsEnabled = true;
                roundButton1.IsEnabled = true;
                roundButton2.IsEnabled = true;
                roundButton3.IsEnabled = true;
            });
        }

        private void mediaElement1_MediaFailed(object sender, ExceptionRoutedEventArgs e)
        {
            Deployment.Current.Dispatcher.BeginInvoke(() =>
            {
                System.Diagnostics.Debug.WriteLine(e.ErrorException.Message);
                MessageBox.Show("加载失败1！");
                textBlock1.Text = "加载失败";
            });
        }

        private void mediaElement1_MediaEnded(object sender, RoutedEventArgs e)
        {
            roundButton1.ImageSource = new BitmapImage(new Uri("/Bilibili7;component/images/play.png", UriKind.Relative));
            mediaElement1.Position = TimeSpan.Zero;
            mediaElement1.Pause();
            Is_Play_Pause = true;
        }

        private void roundButton1_Click(object sender, RoutedEventArgs e)
        {
            if (Is_Loaded)
            {
                if (Is_Play_Pause)
                {
                    roundButton1.ImageSource = new BitmapImage(new Uri("/Bilibili7;component/images/pause.png", UriKind.Relative));
                    Is_Play_Pause = false;
                    mediaElement1.Play();

                }
                else
                {
                    roundButton1.ImageSource = new BitmapImage(new Uri("/Bilibili7;component/images/play.png", UriKind.Relative));
                    Is_Play_Pause = true;
                    mediaElement1.Pause();

                }
            }
        }

        private void superslider1_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {

        }

        private void superslider1_ManipulationStarted(object sender, ManipulationStartedEventArgs e)
        {
            Is_Draging = true;
        }

        private void superslider1_ManipulationCompleted(object sender, ManipulationCompletedEventArgs e)
        {
            Is_Draging = false;
            roundButton1.ImageSource = new BitmapImage(new Uri("/Bilibili7;component/images/pause.png", UriKind.Relative));
            mediaElement1.Position = TimeSpan.FromMilliseconds(superslider1.Value / 10 * total_time);
            mediaElement1.Play();
        }

        private void refresh()
        {
            int k = 0;
            while (true)
            {
                if (k == 1)
                {
                    k = 0;
                }
                else
                {
                    k = 1;
                }


                int m_c_s = 0;//当前播放秒数
                //System.Diagnostics.Debug.WriteLine(danmu_num + "");

                Deployment.Current.Dispatcher.BeginInvoke(() =>
                {
                    m_c_s = (int)mediaElement1.Position.TotalSeconds;
                });
                Thread.Sleep(500);

                Deployment.Current.Dispatcher.BeginInvoke(() =>
                {
                    if (Is_Loaded)
                    {
                        textBlock1.Text = (int)mediaElement1.Position.Minutes + ":" + (int)mediaElement1.Position.Seconds + "/" + (int)mediaElement1.NaturalDuration.TimeSpan.Minutes + ":" + (int)mediaElement1.NaturalDuration.TimeSpan.Seconds;
                        if (!Is_Draging)
                        {
                            superslider1.Value = mediaElement1.Position.TotalMilliseconds / total_time * 10;
                        }
                    }
                });

                if (k == 0)
                {
                    //System.Diagnostics.Debug.WriteLine(m_c_s + "");

                    if ((!Is_Play_Pause) && (Is_Show_Danmu) && (danmu_num < 20))
                    {
                        //int j = 0;
                        for (int i = 0; i < Danmu_Data_list.Count; i++)
                        {
                            if (((int)double.Parse(Danmu_Data_list[i][0]) == m_c_s) && (danmu_num < 10))// && (j < 2))
                            {
                                //System.Diagnostics.Debug.WriteLine(danmu_num + " " + i + " " + Danmu_Data_list[i][4] + " " + "j");
                                Make_zimu(Danmu_Data_list[i][4], int.Parse(Danmu_Data_list[i][3]), int.Parse(Danmu_Data_list[i][2]), Danmu_Data_list[i][1]);
                                //j++;
                            }
                        }
                    }
                }
            }
        }

        private void roundButton2_Click(object sender, RoutedEventArgs e)//退
        {
            if ((int)mediaElement1.Position.TotalSeconds > 15)
            {
                mediaElement1.Position = TimeSpan.FromSeconds(mediaElement1.Position.TotalSeconds - 15);
            }
            else
            {
                mediaElement1.Position = TimeSpan.Zero;
            }
        }

        private void roundButton3_Click(object sender, RoutedEventArgs e)//进
        {
            if ((total_time_-(int)mediaElement1.Position.TotalSeconds) > 15)
            {
                mediaElement1.Position = TimeSpan.FromSeconds(mediaElement1.Position.TotalSeconds + 15);
            }
            else
            {
                mediaElement1.Position = TimeSpan.Zero;
            }
        }

        private void ContentPanel_Tap(object sender, System.Windows.Input.GestureEventArgs e)
        {
            if (Is_show_bar)
            {
                HideBar.Begin();
                Is_show_bar = false;
            }
            else
            {
                ShowBar.Begin();
                Is_show_bar = true;
            }
        }

        public void Make_zimu(string text, int rgb, int size, string type)
        {
            if (text.Length > 25)
            {
                text = text.Substring(0, 25) + "...";
            }
            danmu_text_temp = text;
            danmu_rgb_temp = rgb;
            danmu_size_temp = size;
            danmu_type_temp = type;

            Thread th = new Thread(Move_zimu);
            th.Start();



        }

        public void Move_zimu()
        {
            int speed = 1;
            string text = danmu_text_temp;
            int rgb = danmu_rgb_temp;
            int size = danmu_size_temp;
            string type = danmu_type_temp;
            danmu_num++;

            if (type == "4")//底部
            {
                Deployment.Current.Dispatcher.BeginInvoke(() =>
                {

                    var worker = new BackgroundWorker();
                    TextBlock DanmuText = new TextBlock();

                    worker.DoWork += (s, e) =>
                    {
                        for (int i = 0; i < 1000; i++)
                        {
                            Deployment.Current.Dispatcher.BeginInvoke(() =>
                            {
                                if (Is_Show_Danmu)
                                {
                                    DanmuText.Visibility = Visibility.Visible;
                                }
                                else
                                {
                                    DanmuText.Visibility = Visibility.Collapsed;
                                }
                            });
                            Thread.Sleep(5);
                        }
                    };

                    worker.RunWorkerCompleted += (s, e) =>
                    {
                        Deployment.Current.Dispatcher.BeginInvoke(() =>
                        {
                            DanmuText.Visibility = Visibility.Collapsed;
                            Danmu_Grid.Children.Remove(DanmuText);
                            b_danmu_num--;
                            danmu_num--;

                        });
                    };

                    DanmuText.Text = text;
                    DanmuText.Width = (int)Danmu_Grid.Width;
                    DanmuText.TextAlignment = TextAlignment.Center;
                    DanmuText.TextWrapping = TextWrapping.NoWrap;
                    DanmuText.HorizontalAlignment = HorizontalAlignment.Center;
                    DanmuText.VerticalAlignment = VerticalAlignment.Bottom;
                    DanmuText.FontSize = size;
                    DanmuText.FontWeight = FontWeights.Bold;
                    DanmuText.Foreground = Helper.Format_Convert.RGB_color(rgb);
                    int margin_temp = (b_danmu_num * 26) % ((int)Danmu_Grid.Height - 26);
                    DanmuText.Margin = new Thickness(0, 0, 0, margin_temp);

                    //danmu_list.Add(DanmuText);
                    Danmu_Grid.Children.Add(DanmuText);

                    DanmuText.Visibility = Visibility.Visible;

                    b_danmu_num++;
                    worker.RunWorkerAsync();
                });
            }
            else if (type == "5")//顶部
            {
                Deployment.Current.Dispatcher.BeginInvoke(() =>
                {

                    var worker = new BackgroundWorker();
                    TextBlock DanmuText = new TextBlock();

                    worker.DoWork += (s, e) =>
                    {
                        for (int i = 0; i < 1000; i++)
                        {
                            Deployment.Current.Dispatcher.BeginInvoke(() =>
                            {
                                if (Is_Show_Danmu)
                                {
                                    DanmuText.Visibility = Visibility.Visible;
                                }
                                else
                                {
                                    DanmuText.Visibility = Visibility.Collapsed;
                                }
                            });
                            Thread.Sleep(5);
                        }
                    };

                    worker.RunWorkerCompleted += (s, e) =>
                    {
                        Deployment.Current.Dispatcher.BeginInvoke(() =>
                        {
                            DanmuText.Visibility = Visibility.Collapsed;
                            Danmu_Grid.Children.Remove(DanmuText);

                            t_danmu_num--;
                            danmu_num--;
                        });
                    };

                    DanmuText.Text = text;
                    DanmuText.Width = (int)Danmu_Grid.Width;
                    DanmuText.TextAlignment = TextAlignment.Center;
                    DanmuText.TextWrapping = TextWrapping.NoWrap;
                    DanmuText.HorizontalAlignment = HorizontalAlignment.Center;
                    DanmuText.VerticalAlignment = VerticalAlignment.Top;
                    DanmuText.FontSize = size;
                    DanmuText.FontWeight = FontWeights.Bold;
                    DanmuText.Foreground = Helper.Format_Convert.RGB_color(rgb);
                    int margin_temp = (t_danmu_num * 26) % ((int)Danmu_Grid.Height - 26);
                    DanmuText.Margin = new Thickness(0, margin_temp, 0, 0);

                    //danmu_list.Add(DanmuText);
                    Danmu_Grid.Children.Add(DanmuText);

                    DanmuText.Visibility = Visibility.Visible;

                    t_danmu_num++;

                    worker.RunWorkerAsync();
                });
            }
            else//滚动
            {

                Deployment.Current.Dispatcher.BeginInvoke(() =>
                {

                    var worker = new BackgroundWorker();
                    TextBlock DanmuText = new TextBlock();

                    worker.DoWork += (s, e) =>
                    {
                        for (int i = 0; i < 1000; i++)
                        {
                            Deployment.Current.Dispatcher.BeginInvoke(() =>
                            {
                                //System.Diagnostics.Debug.WriteLine(Is_Show_Danmu+"1111");
                                DanmuText.Margin = new Thickness((int)DanmuText.Margin.Left - speed, (int)DanmuText.Margin.Top, 0, 0);
                                if (Is_Show_Danmu)
                                {
                                    DanmuText.Visibility = Visibility.Visible;
                                }
                                else
                                {
                                    DanmuText.Visibility = Visibility.Collapsed;
                                }
                            });
                            Thread.Sleep(5);
                        }
                    };

                    worker.RunWorkerCompleted += (s, e) =>
                    {
                        Deployment.Current.Dispatcher.BeginInvoke(() =>
                        {
                            DanmuText.Visibility = Visibility.Collapsed;
                            Danmu_Grid.Children.Remove(DanmuText);
                            danmu_num--;
                        });
                    };

                    DanmuText.Text = text;
                    DanmuText.Width = text.Length * (size + 1);
                    DanmuText.TextAlignment = TextAlignment.Left;
                    DanmuText.TextWrapping = TextWrapping.NoWrap;
                    DanmuText.HorizontalAlignment = HorizontalAlignment.Left;
                    DanmuText.VerticalAlignment = VerticalAlignment.Top;
                    DanmuText.FontSize = size;
                    DanmuText.FontWeight = FontWeights.Bold;
                    DanmuText.Foreground = Helper.Format_Convert.RGB_color(rgb);
                    DanmuText.Margin = new Thickness((int)Danmu_Grid.Width, randomGenerator.Next(0, (int)Danmu_Grid.Height - 20), 0, 0);

                    //danmu_list.Add(DanmuText);
                    Danmu_Grid.Children.Add(DanmuText);

                    DanmuText.Visibility = Visibility.Visible;
                    if (((int)DanmuText.Width + (int)Danmu_Grid.Width) / 1000 > 0)
                    {
                        speed = ((int)DanmuText.Width + (int)Danmu_Grid.Width) / 1000 + 1;
                    }
                    //System.Diagnostics.Debug.WriteLine("2222");

                    worker.RunWorkerAsync();
                });

            }
        }

        private void roundToggleButton1_Checked(object sender, RoutedEventArgs e)
        {
            Is_Show_Danmu = true;
        }

        private void roundToggleButton1_Unchecked(object sender, RoutedEventArgs e)
        {
            Is_Show_Danmu = false;
        }

    }
}