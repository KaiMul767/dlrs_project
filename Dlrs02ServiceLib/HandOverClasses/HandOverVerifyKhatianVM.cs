using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dlrs02ServiceLib.HandOverClasses
{
    public class HandOverVerifyKhatianVM
    {
        public class KhatDataModel
        {

            [Required]
            public string ZoneId { get; set; }
            [Required]
            public string KhatianNo { get; set; }
            [Required]
            public string SurveyId { get; set; }
            [Required]
            public string UnitCode { get; set; }
            [Required]
            public string ReferanceId { get; set; }
        };

        public class JwtTokenUser
        {
            public string UserId { get; set; } = "NOUSER";
            public string Password { get; set; } = "#$^&%##%&**^%$*&";
            public int Expirhour { get; set; } = 2;
        }


        public class UserLoginModel
        {
            [Required]
            public string Username { get; set; }
            [Required]
            public string Password { get; set; }
            [Required]

            public string GrantType { get; set; }
            [Required]
            public string ClientId { get; set; }
            [Required]
            public string ClientSecret { get; set; }
            [Required]
            public string Id { get; set; }
            [Required]
            public string Key { get; set; }
            [Required]
            public string Service { get; set; }

        }

        public class ValidationResult
        {
            public bool IsValid { get; set; }
            public string ErrorMessage { get; set; }
        }
    }
}
