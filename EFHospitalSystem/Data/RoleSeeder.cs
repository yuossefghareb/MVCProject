using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace EFHospitalSystem.Data
{
    public static class RoleSeeder
    {
        public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
        {
            // استدعاء RoleManager من الـ Service Provider
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // تحديد أسماء الصلاحيات التي نحتاجها في النظام
            string[] roleNames = { "Admin", "Doctor", "Patient" };

            foreach (var roleName in roleNames)
            {
                // التحقق مما إذا كانت الرول موجودة بالفعل في الداتابيز
                var roleExist = await roleManager.RoleExistsAsync(roleName);

                if (!roleExist)
                {
                    // إنشاء الرول إذا لم تكن موجودة
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }
        }
    }
}
