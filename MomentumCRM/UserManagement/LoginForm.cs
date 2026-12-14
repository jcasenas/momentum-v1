using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.Helpers;
using MomentumCRM.Models;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    // Username and password only. The system finds the agency from the username.
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            AcceptButton = btnLogin;
            btnLogin.Click += async (s, e) => await LoginAsync();
        }

        private async Task LoginAsync()
        {
            lblMessage.Text = "";
            btnLogin.Enabled = false;

            ApiResponse<UserSession> result = await App.Auth.LoginAsync(txtUsername.Text.Trim(), txtPassword.Text);

            btnLogin.Enabled = true;
            if (!result.Success || result.Data == null)
            {
                lblMessage.Text = result.Error;
                return;
            }

            App.Session = result.Data;

            var shell = new ShellForm();
            shell.FormClosed += (s, e) =>
            {
                if (shell.LogoutRequested)
                {
                    txtPassword.Clear();
                    Show();
                }
                else
                {
                    Close();
                }
            };
            shell.Show();
            Hide();
        }
    }
}