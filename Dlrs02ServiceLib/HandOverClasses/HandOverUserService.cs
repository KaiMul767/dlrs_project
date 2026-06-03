using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Dlrs02ServiceLib.HandOverClasses.HandOverVerifyKhatianVM;

namespace Dlrs02ServiceLib.HandOverClasses
{
    public class HandoverUserService
    {

        public HandOverVerifyKhatianVM.ValidationResult IsValidUser(HandOverVerifyKhatianVM.UserLoginModel loginModel)
        {

            if (!(loginModel.Username == "softbd01" && loginModel.Password == "12345678"))
            {
                return new HandOverVerifyKhatianVM.ValidationResult { IsValid = false, ErrorMessage = "Invalid username or password." };
            }

            if (loginModel.GrantType != "app_token")
            {
                return new HandOverVerifyKhatianVM.ValidationResult { IsValid = false, ErrorMessage = "Invalid grant type." };
            }

            if (loginModel.ClientId != "100")
            {
                return new HandOverVerifyKhatianVM.ValidationResult { IsValid = false, ErrorMessage = "Invalid client ID." };
            }

            if (loginModel.ClientSecret != "hxgfuhgsjhsdgjsdgujyhsgjufsdfs")
            {
                return new HandOverVerifyKhatianVM.ValidationResult { IsValid = false, ErrorMessage = "Invalid client secret." };
            }

            if (loginModel.Id != "softbd01")
            {
                return new HandOverVerifyKhatianVM.ValidationResult { IsValid = false, ErrorMessage = "Invalid ID." };
            }

            if (loginModel.Key != "Soft#@!soft")
            {
                return new HandOverVerifyKhatianVM.ValidationResult { IsValid = false, ErrorMessage = "Invalid key." };
            }

            if (loginModel.Service != "softbd01")
            {
                return new HandOverVerifyKhatianVM.ValidationResult { IsValid = false, ErrorMessage = "Invalid service." };
            }

            return new HandOverVerifyKhatianVM.ValidationResult { IsValid = true };
        }
    }
}
