using System;
using System.ComponentModel.DataAnnotations;

namespace ContentDeliveryApi.Models
{
    public class Content
    {
        public Guid Id { get; set; }
        [Required]
        public string Title { get; set; }
        public string Body { get; set; }
        public string[] Tags { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}