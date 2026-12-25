using chillersWebsite.DAL;
using chillersWebsite.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Mail;

namespace chillersWebsite.Controllers
{
    public class OwnerController : Controller
    {
        private readonly ChillerDbContext _context;
        private readonly IPasswordHasher<Owner> _passwordHasher;
        private readonly IConfiguration _configuration;

        public OwnerController(
            ChillerDbContext context,
            IPasswordHasher<Owner> passwordHasher,
            IConfiguration configuration)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
        }

        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return View(new Owner());
            }

            var owner = _context.tblOwner.Find(id);
            if (owner == null)
            {
                return NotFound();
            }

            return View(owner);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Owner owner)
        {
            if (owner.OwnerNum == 0)
            {
                ModelState.Remove("Password");
            }

            bool emailExists = _context.tblOwner.Any(o => o.Email == owner.Email && o.OwnerNum != owner.OwnerNum);
            if (emailExists)
            {
                ModelState.AddModelError("Email", "This email address is already in use by another staff member.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (owner.OwnerNum == 0)
                    {
                        // 1. Generate plain-text temporary password
                        string tempPassword = GenerateTemporaryPassword(8);

                        // 2. Hash the temporary password before storing in SQL Server
                        owner.Password = _passwordHasher.HashPassword(owner, tempPassword);
                        owner.IsFirstLogin = true;

                        _context.tblOwner.Add(owner);
                        await _context.SaveChangesAsync();

                        // 3. Auto-generate clickable link to the password update page
                        string updatePasswordUrl = Url.Action(
                            "Profile",
                            "Home",
                            null,
                            Request.Scheme
                        )!;

                        // 4. Send onboarding email with temporary password + link
                        try
                        {
                            await SendWelcomeEmailAsync(owner, tempPassword, updatePasswordUrl);
                            TempData["SuccessMessage"] = $"Employee added and welcome email sent! Temporary Password: {tempPassword}";
                        }
                        catch (Exception)
                        {
                            // Employee is still saved even if SMTP fails
                            TempData["SuccessMessage"] = $"Employee added (email failed to send). Temporary Password: {tempPassword}";
                        }
                    }
                    else
                    {
                        var existingOwner = _context.tblOwner.Find(owner.OwnerNum);
                        if (existingOwner != null)
                        {
                            existingOwner.Firstname = owner.Firstname;
                            existingOwner.Lastname = owner.Lastname;
                            existingOwner.Email = owner.Email;
                            existingOwner.Postion = owner.Postion;

                            // Re-hash only if a new password was supplied
                            if (!string.IsNullOrWhiteSpace(owner.Password))
                            {
                                existingOwner.Password = _passwordHasher.HashPassword(existingOwner, owner.Password);
                                existingOwner.IsFirstLogin = false;
                            }

                            await _context.SaveChangesAsync();
                        }

                        TempData["SuccessMessage"] = "Employee details updated successfully.";
                    }

                    return RedirectToAction("ManageStaff", "Home");
                }
                catch (DbUpdateException ex)
                {
                    if (ex.InnerException != null && ex.InnerException.Message.Contains("UNIQUE KEY"))
                    {
                        ModelState.AddModelError("Email", "This email address is already in use by another staff member.");
                    }
                    else
                    {
                        ModelState.AddModelError("", "A database error occurred while saving. Please try again.");
                    }
                }
            }

            return View(owner);
        }

        private async Task SendWelcomeEmailAsync(Owner owner, string tempPassword, string updatePasswordUrl)
        {
            var smtpHost = _configuration["Smtp:Host"];
            var smtpPort = int.Parse(_configuration["Smtp:Port"] ?? "587");
            var username = _configuration["Smtp:Username"];
            var password = _configuration["Smtp:Password"];
            var fromEmail = _configuration["Smtp:FromEmail"] ?? username;

            using var message = new MailMessage
            {
                From = new MailAddress(fromEmail!, "Chillers Website"),
                Subject = "Welcome to Chillers - Your Account & Temporary Password",
                IsBodyHtml = true,
                Body = $@"
            <p>Hi {owner.Firstname},</p>
            <p>Your staff account on <strong>Chillers Website</strong> has been created.</p>
            <p><strong>Email:</strong> {owner.Email}<br />
               <strong>Temporary Password:</strong> {tempPassword}</p>
            <p>Click the link below to log in and update your password:</p>
            <p><a href=""{updatePasswordUrl}"" style=""padding:10px 16px;background:#0d6efd;color:#fff;text-decoration:none;border-radius:4px;"">Update My Password</a></p>
            <p>If the button doesn't work, copy and paste this link into your browser:<br />{updatePasswordUrl}</p>"
            };
            message.To.Add(owner.Email);

            using var smtpClient = new SmtpClient(smtpHost, smtpPort)
            {
                Credentials = new NetworkCredential(username, password),
                EnableSsl = true
            };

            await smtpClient.SendMailAsync(message);
        }

        private string GenerateTemporaryPassword(int length = 8)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz23456789!@#$";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private bool OwnerExists(int id)
        {
            return _context.tblOwner.Any(e => e.OwnerNum == id);
        }
    }
}