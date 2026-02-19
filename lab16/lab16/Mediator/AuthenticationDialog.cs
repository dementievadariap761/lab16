using lab16.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab16.Mediator
{
    public class AuthenticationDialog : IMediator
    {
        public string Title { get; private set; }

        public CheckBoxComponent loginOrRegisterChkBx;
        public TextBoxComponent loginUsername, loginPassword;
        public TextBoxComponent regUsername, regPassword, regEmail;
        public ButtonComponent okBtn, cancelBtn;

        private ListBox output;

        public AuthenticationDialog(ListBox listBox)
        {
            output = listBox;

            loginOrRegisterChkBx = new CheckBoxComponent(this);

            loginUsername = new TextBoxComponent(this);
            loginPassword = new TextBoxComponent(this);

            regUsername = new TextBoxComponent(this);
            regPassword = new TextBoxComponent(this);
            regEmail = new TextBoxComponent(this);

            okBtn = new ButtonComponent(this);
            cancelBtn = new ButtonComponent(this);

            Title = "Log in";
        }

        public void Notify(Component sender, string ev)
        {
            if (sender == loginOrRegisterChkBx && ev == "check")
            {
                if (loginOrRegisterChkBx.Checked)
                {
                    Title = "Log in";
                    output.Items.Add("Режим входу");
                }
                else
                {
                    Title = "Register";
                    output.Items.Add("Режим реєстрації");
                }
            }

            if (sender == okBtn && ev == "click")
            {
                if (loginOrRegisterChkBx.Checked)
                {
                    output.Items.Add("Спроба входу...");

                    if (loginUsername.Text == "admin" &&
                        loginPassword.Text == "123")
                        output.Items.Add("Успішна авторизація");
                    else
                        output.Items.Add("Помилка входу");
                }
                else
                {
                    output.Items.Add("Створення користувача...");
                    output.Items.Add("Користувача зареєстровано");
                }
            }

            if (sender == cancelBtn && ev == "click")
            {
                output.Items.Add("Скасування операції");
            }
        }
    }
}
