using AutoMapper;
using Common.Dto;
using Repository.Entities;
using System;
using System;

namespace Service.services
{
    using AutoMapper;
    using Common.Dto;
    using Repository.Entities;

    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Use Path.Combine for cross-platform compatibility
            string imagesPath = Path.Combine(Environment.CurrentDirectory, "Images");

            // Author <-> AuthorDto
            CreateMap<Author, AuthorDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString()))
                .ReverseMap();

            // מיפוי בין Book ל-BookDto
            CreateMap<Book, BookDto>()
                .ForMember(dest => dest.image, opt => opt.MapFrom(src =>
                    string.IsNullOrEmpty(src.imageUrl) ? null : File.ReadAllBytes(Path.Combine(imagesPath, src.imageUrl)))) // קריאת התמונה
                .ForMember(dest => dest.ImageFile, opt => opt.Ignore()) // טיפול בקבצי תמונה בנפרד
                .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Author.Name)); // מיפוי שם המחבר

            // מיפוי בין BookDto ל-Book
            CreateMap<BookDto, Book>()
                .ForMember(dest => dest.imageUrl, opt => opt.MapFrom(src => src.ImageFile != null ? src.ImageFile.FileName : null)) // שימוש בשדה הקובץ
                .ForMember(dest => dest.Author, opt => opt.Ignore()); // התעלמות ממחבר

            //// Book -> BookDto (no file I/O in mapping)
            //CreateMap<Book, BookDto>()
            //    .ForMember(dest => dest.image, opt => opt.Ignore()) // Handle image loading elsewhere
            //    .ForMember(dest => dest.ImageFile, opt => opt.Ignore())
            //    .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Author != null ? src.Author.Name : null));

            //// BookDto -> Book
            //CreateMap<BookDto, Book>()
            //    .ForMember(dest => dest.imageUrl, opt => opt.MapFrom(src => src.ImageFile != null ? src.ImageFile.FileName : null))
            //    .ForMember(dest => dest.AuthorId, opt => opt.MapFrom(src => src.AuthorId))
            //    .ForMember(dest => dest.Author, opt => opt.Ignore());

            //// User <-> UserDto
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ReverseMap();

            // UserLogin -> User
            CreateMap<UserLOgin, User>()
                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password));
        }
   }
};
//    public class MappingProfile : Profile // ירושה מ-Profile של AutoMapper
//    {
//        public MappingProfile()
//        {
//            string path = Environment.CurrentDirectory + "/Images/";

//            // מיפוי בין Author ל-AuthorDto
//            CreateMap<Author, AuthorDto>()
//                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString())); // המרת int ל-string

//            // מיפוי בין Book ל-BookDto
//            CreateMap<Book, BookDto>()
//                .ForMember(dest => dest.image, opt => opt.MapFrom(src =>
//                    string.IsNullOrEmpty(src.imageUrl) ? null : File.ReadAllBytes(Path.Combine(path, src.imageUrl)))) // קריאת התמונה
//                .ForMember(dest => dest.ImageFile, opt => opt.Ignore()) // טיפול בקבצי תמונה בנפרד
//                .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Author.Name)); // מיפוי שם המחבר

//            //// מיפוי בין BookDto ל-Book
//            //CreateMap<BookDto, Book>()
//            //    .ForMember(dest => dest.imageUrl, opt => opt.MapFrom(src => src.ImageFile != null ? src.ImageFile.FileName : null)) // שימוש בשדה הקובץ
//            //    .ForMember(dest => dest.Author, opt => opt.Ignore()); // התעלמות ממחבר

//            CreateMap<BookDto, Book>()
//                .ForMember(dest => dest.imageUrl, opt => opt.MapFrom(src =>
//                    src.ImageFile != null ?
//                    Path.Combine(path, src.ImageFile.FileName) :
//                    null)) // שימוש בשדה הקובץ עם נתיב מלא
//                .ForMember(dest => dest.AuthorId, opt => opt.MapFrom(src => src.AuthorId)) // מיפוי של AuthorId
//                .ForMember(dest => dest.Author, opt => opt.Ignore()); // התעלמות ממחבר

//            // מיפוי בין User ל-UserDto
//            CreateMap<User, UserDto>()
//                .ForMember(dest => dest.Password, opt => opt.Ignore()); // סיסמה לא ממופה ישירות

//            // מיפוי בין UserDto ל-User
//            CreateMap<UserDto, User>()
//                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password.ToString())); // אם יש צורך להמיר ל-string

//            // מיפוי בין AuthorDto ל-Author והפוך
//            CreateMap<AuthorDto, Author>().ReverseMap();

//            // מיפוי בין UserLogin ל-User
//            CreateMap<UserLOgin, User>()
//                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password.ToString())); // המרת int ל-string אם יש צורך
//        }
//    }
//}

////{
////    public class MappingProfile : Profile // ירושה מ-Profile של AutoMapper
////    {
////        public MappingProfile()
////        {
////            string path = Environment.CurrentDirectory + "/Images/";

////            CreateMap<Author, AuthorDto>()
////                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString())); // Convert int to string

////            CreateMap<Book, BookDto>()
//// .ForMember(dest => dest.image, opt => opt.MapFrom(src =>
////               string.IsNullOrEmpty(src.imageUrl)? null : File.ReadAllBytes(Path.Combine(Environment.CurrentDirectory, "Images", src.imageUrl))));                .ForMember(dest => dest.ImageFile, opt => opt.Ignore()) // Handle file uploads differently
////                .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Author.Name));

////            CreateMap<BookDto, Book>()
////                .ForMember(dest => dest.imageUrl, opt => opt.MapFrom(src => src.ImageFile != null ? src.ImageFile.FileName : null)) // Use for File property
////                .ForMember(dest => dest.Author, opt => opt.Ignore());

////            CreateMap<User, UserDto>()
////                .ForMember(dest => dest.Password, opt => opt.Ignore()); // Password should not be mapped directly

////            // Reverse Maps
////            CreateMap<AuthorDto, Author>().ReverseMap();
////            CreateMap<UserDto, User>();
////        }

////private byte[] ConvertImageToByteArray(string imageUrl)
////{
////    // הוסף כאן את הלוגיקה להמיר את ה-URL של התמונה למערך בתים
////    return null; // החזר את התוצאה הנכונה
////}
////}
////}

////    public class MyMapper : Promise
////    {
////        public MyMapper()
////        {


////        }
////        // Book → BookDto (הצגה ללקוח)
////        CreateMap<Book, BookDto>()
////                .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Author.Name))
////                .ForMember(dest => dest.ArrImage, opt => opt.MapFrom(src =>
////                 string.IsNullOrEmpty(src.ImageUrl)? null : File.ReadAllBytes(Path.Combine(Environment.CurrentDirectory, "Images", src.ImageUrl))));

////            // BookDto → Book (קבלה מהלקוח)
////            CreateMap<BookDto, Book>()
////                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.File != null ? src.File.FileName : null))
////                .ForMember(dest => dest.Author, opt => opt.Ignore())



////}
////           // Author → AuthorDto
////             CreateMap<Author, AuthorDto>().ReverseMap();



////            // User → UserDto 
////            CreateMap<User, UserDto>();

////            // UserDto → User
////            CreateMap<UserDto, User>()
////               .ForMember(dest => dest.Password, opt => opt.Ignore());

////    // UserRegisterDto -> User
////    CreateMap<UserRegisterDto, User>();

////            // UserLoginDto → User (לצורך אימות התחברות, אם יש צורך)
////            CreateMap<UserLoginDto, User>()
////                .ForMember(dest => dest.Id, opt => opt.Ignore());

////    // UserUpdate → User
////    CreateMap<UserUpdate, User>()
////                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

////            // UserUpdate2 → User
////            CreateMap<UserUpdate2, User>()
////                .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));

////        }
////    }
////}
////}
////..//...........................
////using AutoMapper;
////using Common.Dto;

////public class MappingProfile : Profile
////{
////    public MappingProfile()
////    {
////        CreateMap<Author, AuthorDto>()
////            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.ToString())); // assuming you want to convert int to string

////        CreateMap<Book, BookDto>()
////            .ForMember(dest => dest.image, opt => opt.MapFrom(src => ConvertImageToByteArray(src.imageUrl))) // Use a method to convert the image URL to a byte array if necessary
////            .ForMember(dest => dest.ImageFile, opt => opt.Ignore()); // Assuming you handle file uploads differently


////        CreateMap<Book, BookDto>()
////                .ForMember(dest => dest.AuthorName, opt => opt.MapFrom(src => src.Author.Name))
////                .ForMember(dest => dest.ArrImage, opt => opt.MapFrom(src =>
////                 string.IsNullOrEmpty(src.ImageUrl) ? null : File.ReadAllBytes(Path.Combine(Environment.CurrentDirectory, "Images", src.ImageUrl)))) / Assuming you fetch image as a byte array if needed
////            .ForMember(dest => dest.LendDto, opt => opt.MapFrom(src => new LendDto
////            {
////                Date = src.Lend.Date, 
////                IsReturn = src.Lend.IsReturn,
////            }));

////        CreateMap<BookDto, Book>()
////            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.File != null ? src.File.FileName : null))
////            .ForMember(dest => dest.Lend, opt => opt.MapFrom(src => new Lend
////            {
////                Date = src.LendDto.Date,
////                IsReturn = src.LendDto.IsReturn,
////            }))
////           .ForMember(dest => dest.AuthorId, opt => opt.MapFrom(src => src.AuthorId)); // Assuming AuthorId is present in the DTO
////        CreateMap<User, UserDto>()
////            .ForMember(dest => dest.password, opt => opt.Ignore()); // Password should not be mapped directly

////        // Reverse Maps
////        CreateMap<AuthorDto, Author>();
////        CreateMap<BookDto, Book>();
////        CreateMap<UserDto, User>().ReverseMap();
////    }

////    private byte[] ConvertImageToByteArray(string imageUrl)
////    {
////        // Implement the logic to convert image URL to byte array if necessary
////        return null; // Placeholder
////    }
////}








