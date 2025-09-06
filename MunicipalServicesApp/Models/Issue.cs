using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MunicipalServicesApp.Models
{
    [DataContract]
    public class Issue
    {
        public Issue(string id, string location, string category, string description, string attachmentPath, DateTime createdAt, string status)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            Location = location ?? throw new ArgumentNullException(nameof(location));
            Category = category ?? throw new ArgumentNullException(nameof(category));
            Description = description ?? throw new ArgumentNullException(nameof(description));
            AttachmentPath = attachmentPath ?? throw new ArgumentNullException(nameof(attachmentPath));
            CreatedAt = createdAt;
            Status = status ?? throw new ArgumentNullException(nameof(status));
        }

        [DataMember] public string Id { get; set; }
        [DataMember] public string Location { get; set; }
        [DataMember] public string Category { get; set; }
        [DataMember] public string Description { get; set; }
        [DataMember] public string AttachmentPath { get; set; }
        [DataMember] public DateTime CreatedAt { get; set; }
        [DataMember] public string Status { get; set; }

        public override string ToString()
        {
            return $"{CreatedAt:yyyy-MM-dd HH:mm} | {Category} @ {Location} | {Status}";
        }
    }
}
