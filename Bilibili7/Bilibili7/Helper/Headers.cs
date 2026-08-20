using System;
using System.IO;
using System.Net;
using System.Threading;
using System.Windows;
using System.IO.IsolatedStorage;

namespace Bilibili7.Helper
{
    public class Headers
    {
        public const string UserAgent = "Mozilla/5.0 (compatible; MSIE 9.0; Windows Phone OS 7.5; Trident/5.0; IEMobile/9.0)";
        public const string Referer = "https://www.bilibili.com/";
        public const string Accept = "application/json, text/json, text/javascript";
        public const string Cookie = "buvid3=C34C5C9C-B7B2-86C2-8E3D-9CC9BE4AFBE817239infoc; " +
                            "b_nut=1777892817; " +
                            "_uuid=F851DC107-89105-AAC1-ED92-CB43F5F35AB717895infoc; " +
                            "buvid_fp=4a61568747d834feca3ef8889baee5f2; " +
                            "buvid4=C55DD66E-D76D-47C3-066F-C38205A088F040554-026050419-Z7yXV+Eovmz2D4XbodKKcQ%3D%3D; " +
                            "theme-tip-show=SHOWED; " +
                            "theme-avatar-tip-show=SHOWED; " +
                            "rpdid=|(Y|~~lRk)~0J'u~~~)mJJ~u; " +
                            "hit-dyn-v2=1; " +
                            "PVID=1; " +
                            "LIVE_BUVID=AUTO2817794608028343; " +
                            "theme-switch-show=SHOWED; " +
                            "DedeUserID=3493289055488901; " +
                            "DedeUserID__ckMd5=dd1b13b683924ff9; " +
                            "CURRENT_QUALITY=64; " +
                            "ogv_device_support_dolby=0; " +
                            "ogv_device_support_hdr=0; " +
                            "bili_ticket=eyJhbGciOiJIUzI1NiIsImtpZCI6InMwMyIsInR5cCI6IkpXVCJ9.eyJleHAiOjE3ODY0Mzc3NjQsImlhdCI6MTc4NjE3ODUwNCwicGx0IjotMX0.jAhxVCIHIGM7lti5JUKcTlgCJtIsKsPK8l2k3cDKR5c; " +
                            "bili_ticket_expires=1786437704; " +
                            "SESSDATA=" + 
                            "bili_jct=0ca743126a1e717a6a67faf1199ce9d1; " +
                            "home_feed_column=5; " +
                            "browser_resolution=1600-783; " +
                            "sid=8a36w936; " +
                            "CURRENT_FNVAL=4048; " +
                            "bp_t_offset_3493289055488901=1234751351834017792; " +
                            "b_lsid=64A52E1F_19FE9AC0C8E";
    }
}
