using Philoflix.Commands;
using Philoflix.Models;
using Philoflix.Services;
using Philoflix.Views.Pages;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Philoflix.ViewModels;


public class VerificationPageViewModel : NotificationService
{
    private List<User> users;

    public List<User> Users
    {
        get => users;
        set
        {
            users = value;
            OnPropertyChanged();
        }
    }
    //===========================================================================================

    //Sended Code
    public string new_verification_code { get; set; }

    //User's entered code
    private string entered_code;


    public string Entered_code
    {
        get { return entered_code; }
        set { entered_code = value; OnPropertyChanged(); }
    }
    //===========================================================================================
    public ICommand submitbtn { get; set; }
    //===========================================================================================
    //For Sign up page user
    private User user1;

    public User User1
    {
        get { return user1; }
        set { user1 = value; OnPropertyChanged(); }
    }
    //===========================================================================================
    public VerificationPageViewModel(User user)
    {

        var folder = new DirectoryInfo("../../../Database");
        var fullpath = Path.Combine(folder.FullName, "Users.json");
        FileInfo fileInfo = new FileInfo(fullpath);
        if (File.Exists(fullpath) && fileInfo.Length != 0)
        {
            var jsontxt = File.ReadAllText(fullpath);
            Users = JsonSerializer.Deserialize<List<User>>(jsontxt);
        }
        else
            Users = new();

        Random random = new Random();
        int num = random.Next(1000, 9999);
        User1 = user;
        string emailTemplate = $@"<!DOCTYPE html>
             <html lang=""en"">
             <head>
                 <meta charset=""UTF-8"">
                 <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
                 <title>Email Verification</title>
             </head>
             <body style=""font-family: Arial, sans-serif; background-color: #f5f5f5; color: #333; margin: 0; padding: 0; text-align: center;"">
             
                 <div style=""width: 80%; margin: 20px auto; background-color: #fff; border-radius: 8px; box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);"">
                     <header style=""background-color: #4CAF50; color: #fff; padding: 15px; border-top-left-radius: 8px; border-top-right-radius: 8px;"">
                         <h1>Email Verification</h1>
                     </header>
             
                     <main style=""padding: 20px;"">
                         <p>Hello,</p>
                         <p>Your verification code is: <strong>{num.ToString()}</strong></p>
                         <p>Thank you for using our service.</p>
                     </main>
             
                     <footer style=""text-align: center; padding: 10px; background-color: #4CAF50; color: #fff; border-bottom-left-radius: 8px; border-bottom-right-radius: 8px;"">
                         &copy; 2023 PhiloFlix
                     </footer>
                 </div>
             
             </body>
             </html>";

        EmailService.SendEmail(user.Email, "Verification code", emailTemplate);
        new_verification_code = num.ToString();
        submitbtn = new RelayCommand(submit!);
    }

    public VerificationPageViewModel(User user, bool for_change_pass)
    {

        var folder = new DirectoryInfo("../../../Database");
        var fullpath = Path.Combine(folder.FullName, "Users.json");

        if (File.Exists(fullpath))
        {
            var jsontxt = File.ReadAllText(fullpath);
            Users = JsonSerializer.Deserialize<List<User>>(jsontxt);
        }


        Random random = new Random();
        int num = random.Next(1000, 9999);
        User1 = user;
        string emailTemplate = $@"<!DOCTYPE html>
             <html lang=""en"">
             <head>
                 <meta charset=""UTF-8"">
                 <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
                 <title>Email Verification</title>
             </head>
             <body style=""font-family: Arial, sans-serif; background-color: #f5f5f5; color: #333; margin: 0; padding: 0; text-align: center;"">
             
                 <div style=""width: 80%; margin: 20px auto; background-color: #fff; border-radius: 8px; box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);"">
                     <header style=""background-color: #4CAF50; color: #fff; padding: 15px; border-top-left-radius: 8px; border-top-right-radius: 8px;"">
                         <h1>Email Verification</h1>
                     </header>
             
                     <main style=""padding: 20px;"">
                         <p>Hello,</p>
                         <p>Your verification code is: <strong>{num.ToString()}</strong></p>
                         <p>Thank you for using our service.</p>
                     </main>
             
                     <footer style=""text-align: center; padding: 10px; background-color: #4CAF50; color: #fff; border-bottom-left-radius: 8px; border-bottom-right-radius: 8px;"">
                         &copy; 2023 PhiloFlix
                     </footer>
                 </div>
             
             </body>
             </html>";

        EmailService.SendEmail(user.Email, "Verification code", emailTemplate);
        new_verification_code = num.ToString();
        submitbtn = new RelayCommand(submit_for_change_pass!);
    }

    public void submit_for_change_pass(object pa)
    {
        if (entered_code == new_verification_code)
        {

            if (pa is Page page)
            {
                var change_pass_page = new ChangePassPageView();
                change_pass_page.DataContext = new ChangePassPageViewModel(Users, User1);
                page.NavigationService.Navigate(change_pass_page);
            }
        }

    }




    public void submit(object pa)
    {
        if (entered_code == new_verification_code)
        {
            Users.Add(User1 as User);
            var users = JsonSerializer.Serialize<List<User>>(Users);
            File.WriteAllText("../../../Database/Users.json", users);
            if (pa is Page page)
            {
                var welcome_page = new WelcomePageView();
                page.NavigationService.Navigate(welcome_page);
            }
        }

    }

}
