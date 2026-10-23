using baYan.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Accounts.DTOs
{
    public class AddAccountDto
    {
        public int Id { get; set; }
        public AccountType AccountType { get; set; }

        [Required(ErrorMessage = "يجيب ادخال اسم الحساب")]
        public string Name { get; set; }
        public string Code { get; set; }
        public string? MainAcount { get; set; }
        public string? ParentAcount { get; set; }    
        public string? GrandAcount { get; set; }
        public int ParentId { get; set; }
        public int ParentLavel { get; set; }
        public string? ParentCode { get; set; }
        public bool HasChildern { get; set; }
        public int? LastMainCode {  get; set; } 
        public int? LastChildCode {  get; set; } 
        
        [Required(ErrorMessage = "يجيب اختيار نوع الحساب")]
        public int? IsMainAccount { get; set; }
        public AccountsGategory? Category { get; set; }
    }
}
