using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using MomentumCRM.domain.entities;
using MomentumCRM.domain.enums;

namespace MomentumCRM.domain.rules
{
    // Validation for the Customers screen. The API runs it before saving.
    public static class CustomerRules
    {
        // branchingEnabled: the agency has branches, so every customer must belong to one
        // countryCode: the agency's country, so the mobile number is checked the way that country writes it
        public static List<string> Validate(Customer x, bool branchingEnabled, string? countryCode = null)
        {
            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(x.Name))
                errors.Add("Name is required.");
            else if (x.Name.Trim().Length > 100)
                errors.Add("Name must be 100 characters or less.");
            else if (x.Name.Any(char.IsDigit))
                errors.Add("Name must not contain numbers.");

            if (!string.IsNullOrWhiteSpace(x.Email))
            {
                string email = x.Email!.Trim();
                if (email.Length > 150)
                {
                    errors.Add("Email must be 150 characters or less.");
                }
                else
                {
                    try
                    {
                        if (new MailAddress(email).Address != email)
                            errors.Add("Enter a valid email address.");
                    }
                    catch (FormatException)
                    {
                        errors.Add("Enter a valid email address.");
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(x.MobileNumber)
                && !PhoneFormats.TryNormalize(countryCode ?? PhoneFormats.DefaultCode, x.MobileNumber, out _, out string phoneError))
                errors.Add(phoneError);

            if (!string.IsNullOrWhiteSpace(x.InternalNotes) && x.InternalNotes!.Trim().Length > 1000)
                errors.Add("Internal notes must be 1000 characters or less.");

            if (!Enum.IsDefined(typeof(ContentType), x.ContentType))
                errors.Add("Select a content type.");

            if (!Enum.IsDefined(typeof(CustomerStatus), x.Status))
                errors.Add("Select a status.");

            // Only Prospects can be without a manager
            if (x.Status != CustomerStatus.Prospect && x.ManagerId == null)
                errors.Add("Assign a manager. Only Prospects can be without one.");

            if (branchingEnabled && x.BranchId == null)
                errors.Add("Select a branch.");

            return errors;
        }
    }
}