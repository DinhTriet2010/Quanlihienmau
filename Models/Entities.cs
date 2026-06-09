using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuanLyHienMau.Models.Entities;

namespace QuanLyHienMau.Models
{
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }

    public class EventViewModel
    {
        public SuKienHienMau Event { get; set; }
        public int Registrations { get; set; }
        public int Accepted { get; set; }
        public string Status { get; set; }
    }
}