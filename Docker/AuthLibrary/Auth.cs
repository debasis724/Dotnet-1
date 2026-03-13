namespace AuthLibrary
{
    public static class Auth
    {
        public static string SignIn(string username, string password)
        {
            string msg = "";
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                msg = "Please provide username and password";
            }
            else
            {
                if((username == "vicky") && (password == "vicky"))
                {
                    msg = "SignIn Success";
                }
                else
                {
                    msg = "Authentication fialed";
                }
            }
            return msg;
        }
    }
}
