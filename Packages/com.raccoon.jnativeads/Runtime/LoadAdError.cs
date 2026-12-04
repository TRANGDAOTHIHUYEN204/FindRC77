using UnityEngine;

namespace JKit.Monetize.Ads
{
    public class LoadAdError
    {
        private string message;

        // Đọc message ngay rồi Dispose: giữ AndroidJavaObject thì global ref Java chỉ được thả khi finalizer chạy.
        public LoadAdError(UnityEngine.AndroidJavaObject error)
        {
            if (error == null) return;
            try
            {
                message = error.Call<string>("toString");
            }
            catch
            {
                message = "(android error)";
            }
            finally
            {
                error.Dispose();
            }
        }

        // ctor để hỗ trợ iOS (UnitySendMessage gửi chuỗi JSON hoặc thông báo)
        public LoadAdError(string message)
        {
            this.message = message;
        }

        public string Message
        {
            get
            {
                return string.IsNullOrEmpty(message) ? null : message;
            }
        }

        public override string ToString()
        {
            return Message ?? base.ToString();
        }
    }
}