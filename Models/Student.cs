
using System;

namespace thuchanhweb1.Models
{
    public class Student
    {
        public int Id { get; set; }                     // Mã sinh viên
        public string? Name { get; set; }               // Họ tên
        public DateTime DateOfBirth { get; set; }       // Ngày sinh
        public Branch Branch { get; set; }              // Ngành học
        public Gender Gender { get; set; }              // Giới tính
        public bool IsRegular { get; set; }             // Hệ học: chính quy (true) / không chính quy (false)
        public string? Address { get; set; }            // Địa chỉ
        public string? Email { get; set; }              // Email
        public string? Password { get; set; }           // Mật khẩu (demo)
    }
}
