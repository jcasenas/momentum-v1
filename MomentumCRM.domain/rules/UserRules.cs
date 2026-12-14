using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.rules
{
    // Validation for the Users screen. The API runs it before saving.
    public static class UserRules
    {
        // countryCode: the agency's country, so the mobile number is checked the way that country writes it
        public static List<string> Validate(Employee x, bool creating, bool branchingEnabled, string? countryCode = null)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(x.FullName))
                errors.Add("Full name is required.");
            else if (x.FullName.Trim().Length > 100)
                errors.Add("Full name must be 100 characters or less.");
            else if (x.FullName.Any(char.IsDigit))
                errors.Add("Full name must not contain numbers.");

            // Email and mobile number are optional
            if (!string.IsNullOrWhiteSpace(x.Email) && !ContactRules.IsValidEmail(x.Email))
                errors.Add("Enter a valid email address.");

            if (!string.IsNullOrWhiteSpace(x.MobileNumber)
                && !PhoneFormats.TryNormalize(countryCode ?? PhoneFormats.DefaultCode, x.MobileNumber, out _, out string phoneError))
                errors.Add(phoneError);

            if (creating)
            {
                string username = (x.Username ?? "").Trim();
                if (!Regex.IsMatch(username, "^[A-Za-z0-9._]{3,30}$"))
                    errors.Add("Username must be 3 to 30 letters, numbers, dots or underscores.");

                errors.AddRange(ValidatePassword(x.Password));
            }

            // The Super Admin is created by the system, never from the Users screen
            if (!Enum.IsDefined(typeof(Role), x.Role) || x.Role == Role.SuperAdmin)
                errors.Add("Select a role.");

            // Only Staff have a staff type
            if (x.Role == Role.Staff)
            {
                if (x.StaffType == null || !Enum.IsDefined(typeof(StaffType), x.StaffType.Value))
                    errors.Add("Select a staff type for Staff.");
            }
            else if (x.StaffType != null)
            {
                errors.Add("Only Staff have a staff type.");
            }

            // Admins see every branch, so they don't need one
            if (branchingEnabled && x.Role != Role.Admin && x.BranchId == null)
                errors.Add("Select a branch.");

            return errors;
        }

        public static List<string> ValidatePassword(string? password)
        {
            var errors = new List<string>();

            if (string.IsNullOrEmpty(password) || password!.Length < 6)
                errors.Add("Password must be at least 6 characters.");
            else if (password.Length > 100)
                errors.Add("Password must be 100 characters or less.");

            return errors;
        }
    }
}