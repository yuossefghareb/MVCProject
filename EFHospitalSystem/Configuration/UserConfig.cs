//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Reflection.Emit;
//using System.Text;
//using System.Threading.Tasks;
//using EFHospitalSystem.Entities;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;

//namespace EFHospitalSystem.Configuration
//{
//    public class UserConfig : IEntityTypeConfiguration<User>
//    {
//        public void Configure(EntityTypeBuilder<User> builder)
//        {
//           builder.ToTable(nameof(User));

//          builder.Property(x => x.Version).IsRowVersion();

//            builder.HasIndex(x => x.NationalId)
//             .IsUnique();

//            builder.HasQueryFilter(e => !e.IsDeleted);
//            builder
//             .Property(x => x.Version)
//             .IsRowVersion();

//                    builder.HasCheckConstraint(
//                    "CK_User_DOB",
//                    "DateOfBirth < GETDATE()"
//                );


//            builder
//            .Property<DateTime>("CreatedAt");
//        }
//    }
//}
