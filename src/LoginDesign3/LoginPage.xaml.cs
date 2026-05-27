using System;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace LoginDesign3
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LoginPage : ContentPage
    {
        private FirebaseHelper _firebaseHelper = new FirebaseHelper();
        // SECURITY: 학습용 더미 자격증명. 실제 운영에서는 환경변수 또는 시크릿 매니저로 주입할 것.
        private const string AdminUsername = "<ADMIN_ID>";
        private const string AdminPassword = "<ADMIN_PASSWORD>";

        public event EventHandler LoginSuccessful;

        public LoginPage()
        {
            InitializeComponent();
            ClearLoginState();  // 로그인 상태 초기화
        }

        private void ClearLoginState()
        {
            Preferences.Remove("LoggedInUsername");
            Preferences.Remove("PatientName");
            Preferences.Remove("PatientId");
            Preferences.Remove("IsAdmin");
        }

        public User LoggedInUser { get; private set; }

        private async void LoginButton_Clicked(object sender, EventArgs e)
        {
            string username = txtUserName.Text;
            string password = txtPassword.Text;

            if (username == AdminUsername && password == AdminPassword)
            {
                await DisplayAlert("로그인 성공", "관리자용 로그인 성공", "OK");
                Preferences.Set("PatientName", "관리자");
                Preferences.Set("PatientId", "");
                Preferences.Set("IsAdmin", true);  // 관리자 플래그 설정
                LoggedInUser = new User { Username = AdminUsername, Name = "관리자" };  // 관리자 정보 설정
                LoginSuccessful?.Invoke(this, EventArgs.Empty);
                await Navigation.PopAsync();
                return;
            }

            var user = await _firebaseHelper.GetUserByUsernameAndPassword(username, password);

            if (user != null)
            {
                await DisplayAlert("로그인 성공", "환영합니다!", "OK");
                Preferences.Set("PatientName", user.Name);
                Preferences.Set("PatientId", user.PatientId);
                Preferences.Set("IsAdmin", false);  // 일반 사용자 플래그 설정
                LoggedInUser = user;  // 사용자 정보 설정
                LoginSuccessful?.Invoke(this, EventArgs.Empty);
                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("로그인 실패", "아이디 또는 비밀번호가 잘못되었습니다.", "OK");
            }
        }




        private async void JoinButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new JoinPage());
        }

        private async void ForgotIdNPasswordBtn_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new IdPwRecoveryPage());
        }
    }
}
