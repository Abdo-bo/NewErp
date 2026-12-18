using Almotkaml.Attributes;
using Almotkaml.HR.Models.Resources;
using Almotkaml.HR.Resources;
using Almotkaml.Resources;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Almotkaml.HR.Models
{
    public class PersonalModel : IValidatable
    {
        public int EmployeeId { get; set; }

        /// <summary>
        /// add by ali alherbade 19-08-2019
        /// </summary>
        /// 
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.IsActive))]
        public bool IsActive { get; set; }
        [RegularExpression(@"^[\u0600-\u06FF,-][ \u0600-\u06FF,-]*$", ErrorMessage = "الرجاء إدخال حروف عربية فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
            ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.FirstName))]
        public string FirstName { get; set; }
        [RegularExpression(@"^[\u0600-\u06FF,-][ \u0600-\u06FF,-]*$", ErrorMessage = "الرجاء إدخال حروف عربية فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
           ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
          Name = nameof(Title.FatherName))]
        public string FatherName { get; set; }
        [RegularExpression(@"^[\u0600-\u06FF,-][ \u0600-\u06FF,-]*$", ErrorMessage = "الرجاء إدخال حروف عربية فقط")]
        [Required(ErrorMessageResourceType = typeof(SharedMessages),
           ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
          Name = nameof(Title.GrandfatherName))]
        public string GrandfatherName { get; set; }
        [RegularExpression(@"^[\u0600-\u06FF,-][ \u0600-\u06FF,-]*$", ErrorMessage = "الرجاء إدخال حروف عربية فقط")]
        [Display(ResourceType = typeof(Title),
          Name = nameof(Title.LastName))]
        public string LastName { get; set; }


        [RegularExpression(@"^[a-zA-Z]+[a-zA-Z-_]*$", ErrorMessage = "الرجاء إدخال حروف إنجليزية فقط")]
        [Display(ResourceType = typeof(Title),
          Name = nameof(Title.EnglishFirstName))]
        public virtual string EnglishFirstName { get; set; }

        [RegularExpression(@"^[a-zA-Z]+[a-zA-Z-_]*$", ErrorMessage = "الرجاء إدخال حروف إنجليزية فقط")]
        [Display(ResourceType = typeof(Title),
          Name = nameof(Title.EnglishFatherName))]
        public virtual string EnglishFatherName { get; set; }

        [RegularExpression(@"^[a-zA-Z]+[a-zA-Z-_]*$", ErrorMessage = "الرجاء إدخال حروف إنجليزية فقط")]
        [Display(ResourceType = typeof(Title),
          Name = nameof(Title.EnglishGrandfatherName))]
        public virtual string EnglishGrandfatherName { get; set; }

        [RegularExpression(@"^[a-zA-Z]+[a-zA-Z-_]*$", ErrorMessage = "الرجاء إدخال حروف إنجليزية فقط")]
        [Display(ResourceType = typeof(Title),
          Name = nameof(Title.EnglishLastName))]
        public virtual string EnglishLastName { get; set; }

        [RegularExpression(@"^[a-zA-Z\u0600-\u06FF,-][ a-zA-Z-_\u0600-\u06FF,-]*$", ErrorMessage = "ادخل حروف فقط")]
        [Display(ResourceType = typeof(Title),
          Name = nameof(Title.MotherName))]
        public string MotherName { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
           ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
          Name = nameof(Title.Gender))]
        public Gender Gender { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
           ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Date]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.BirthDate))]
        public string BirthDate { get; set; }

        //[Required(ErrorMessageResourceType = typeof(SharedMessages),
        //   ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [RegularExpression(@"^[a-zA-Z\u0600-\u06FF,-][ a-zA-Z-_\u0600-\u06FF,-]*$", ErrorMessage = "ادخل حروف فقط")]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.BirthPlace))]
        public string BirthPlace { get; set; }

        [MaxLength(12, ErrorMessageResourceType = typeof(ValidationMessages),
            ErrorMessageResourceName = nameof(ValidationMessages.NationalNumber))]
        [MinLength(12, ErrorMessageResourceType = typeof(ValidationMessages),
            ErrorMessageResourceName = nameof(ValidationMessages.NationalNumber))]
        [Range(119000000000, 230000000000, ErrorMessage = "الرجاء التأكد من الرقم الوطني")]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.NationalNumber))]
        public string NationalNumber { get; set; }

        [Required(ErrorMessageResourceType = typeof(SharedMessages),
           ErrorMessageResourceName = nameof(SharedMessages.IsRequired))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Religion))]
        public Religion Religion { get; set; }

        public IEnumerable<NationalityListItem> NationalityList { get; set; } = new HashSet<NationalityListItem>();

        public IEnumerable<ImportSalaryGridRow> ImportSalaryGrid { get; set; } = new HashSet<ImportSalaryGridRow>();
        public IEnumerable<CheckEmployeeGridRow > CheckEmployeeGrid { get; set; } = new HashSet<CheckEmployeeGridRow>();

        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Nationality))]
        public int? NationalityId { get; set; }

        public IEnumerable<BranchListItem> BranchList { get; set; } = new HashSet<BranchListItem>();

        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Branch))]
        public int? BranchId { get; set; }

        public IEnumerable<PlaceListItem> PlaceList { get; set; } = new HashSet<PlaceListItem>();

        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Place))]
        public int? PlaceId { get; set; }

        [RegularExpression(@"^[a-zA-Z\u0600-\u06FF,-][ a-zA-Z-_\u0600-\u06FF,-]*$", ErrorMessage = "ادخل حروف فقط")]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Address))]
        public string Address { get; set; }

        //[RegularExpression(@"^[0-9 +]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [MaxLength(14, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.MobileNumber))]
        [MinLength(10, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = nameof(ValidationMessages.MobileNumber))]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Phone))]
        public string Phone { get; set; }

        //[RegularExpression(@"^[a-zA-Z]+[a-zA-Z-_@.][0-9]*$", ErrorMessage = "الرجاء إدخال حروف إنجليزية فقط")]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.Email))]
        public string Email { get; set; }

        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.SocialStatus))]
        public SocialStatus SocialStatus { get; set; }

        [RegularExpression(@"^[0-9]*$", ErrorMessage = "االرجاء إدخال ارقام فقط")]
        [Range(1,50, ErrorMessage = "الرجاء التأكد من عدد الأبناء")]
        [Display(ResourceType = typeof(Title),
            Name = nameof(Title.ChildernCount))]
        public int? ChildernCount { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.LibyanOrForeigner))]
        public LibyanOrForeigner LibyanOrForeigner { get; set; }
        [Display(ResourceType = typeof(Title), Name = nameof(Title.BloodType))]
        public BloodType BloodType { get; set; }
        public byte[] Image { get; set; }
        public bool ImageIsSet => Image != null && Image.Length > 0;
        public bool HaveImage { get; set; }
        public BookletModel Booklet { get; set; }
        public PassportModel Passport { get; set; }
        public IdentificationCardModel IdentificationCard { get; set; }
        public ContactInfoModel ContactInfo { get; set; }
        public bool CanSubmit { get; set; }


        public class ImportSalaryGridRow
        {
            public int EmployeeId { get; set; }
            public string JobNumber { get; set; }
            public string ArabicFullName { get; set; }
            public int financialnumberMinistry { get; set; }
        }
        public class CheckEmployeeGridRow
        {
            public int EmployeeId { get; set; }
            public string JobNumber { get; set; }
            public string ArabicFullName { get; set; }
            public int financialnumberMinistry { get; set; }
        }
        public virtual void Validate(ModelState modelState)
        {
            if (LibyanOrForeigner == LibyanOrForeigner.Libyan &&
                string.IsNullOrWhiteSpace(NationalNumber))
                modelState.AddError(m => NationalNumber,
                    string.Format(SharedMessages.IsRequired, Title.NationalNumber));
        }
    }
}