using System.Linq;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace IMCAPI.DB.Entities
{
    internal static class UtcTimestamps
    {
        internal static DateTime? Of(DateTime? value) => value is { } time
            ? DateTime.SpecifyKind(time, DateTimeKind.Utc)
            : null;
    }

    public class ItemDTO
    {
        public int Id { get; set; }
        public string Label { get; set; }
        public string Icon { get; set; }
        public int? ParentId { get; set; }
        public string? Attributes { get; set; }
        public int AttachmentCount { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public ItemDTO? Parent { get; set; }
        public List<ItemDTO> Children { get; set; } = new();
        public List<AttachmentDTO> Attachments { get; set; } = new();
        public ItemDTO()
        {
            Icon = "";
            Label = "";
        }
        public ItemDTO(int id, string label, string? attributes, int? parentId, List<Attachment> attachments, DateTime? updatedAt = null)
        {
            Id = id;
            Label = label;
            Attributes = attributes;
            ParentId = parentId;
            UpdatedAt = UtcTimestamps.Of(updatedAt);
            Parent = null;
            Children = new();
            Attachments = attachments.Count() > 0 ? attachments.Select(x => new AttachmentDTO(x)).ToList() : new List<AttachmentDTO>();
            Icon = "";
        }
        public ItemDTO(Item data, bool includeChildren = true) : this(data, includeChildren, new HashSet<int>(), 0) { }

        private const int ParentDepthLimit = 512;

        private ItemDTO(Item data, bool includeChildren, HashSet<int> visited, int parentDepth)
        {
            Id = data.Id;
            var alreadyVisited = !visited.Add(data.Id);
            Label = data.Label;
            Attributes = data.Attributes;
            ParentId = data.ParentId;
            UpdatedAt = UtcTimestamps.Of(data.UpdatedAt);
            Parent = !alreadyVisited && parentDepth < ParentDepthLimit && data.Parent != null
                ? new ItemDTO(data.Parent, includeChildren: false, new HashSet<int>(visited), parentDepth + 1)
                : null;
            Children = !alreadyVisited && includeChildren && data.Children != null && data.Children.Any()
                ? data.Children.Where(x => !visited.Contains(x.Id)).Select(x => new ItemDTO(x, includeChildren: true, new HashSet<int>(visited), 0)).ToList()
                : new List<ItemDTO>();
            Attachments = data.Attachments.Count() > 0 ? data.Attachments.Select(x => new AttachmentDTO(x)).ToList() : new List<AttachmentDTO>();
            Icon = "";
        }
    }


    public class AttachmentDTO
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public string? Type { get; set; }
        public string? FileName { get; set; }
        public string? FilePath { get; set; }
        public string? ThumbnailBase64 { get; set; }
        public string? Attributes { get; set; }
        public AttachmentDTO()
        {
        }
        public AttachmentDTO(Attachment data)
        {
            Id = data.Id;
            ItemId = data.ItemId;
            Type = data.Type;
            FileName = data.FileName;
            FilePath = data.FilePath;
            ThumbnailBase64 = data.ThumbnailBase64;
            Attributes = data.Attributes;
        }
    }


    public class ConstantsDTO
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Label { get; set; }
        public string Icon { get; set; }
        public string? Group { get; set; }
        public string? Description { get; set; }
        public int SortOrder { get; set; }
        public string? DataType { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public int? ParentId { get; set; }
        public ConstantsDTO? Parent { get; set; }
        public List<ConstantsDTO> Children { get; set; } = new();

        public ConstantsDTO()
        {
            Icon = "";
            Label = "";
            Code = "";
        }

        public ConstantsDTO(int id, string? group, string label, string? description, int sortOrder, int? parentId, ConstantsDTO? parent, List<ConstantsDTO> children, string? dataType = null, string? code = null, DateTime? updatedAt = null)
        {
            Id = id;
            Group = group;
            Label = label;
            Code = code ?? label;
            Description = description;
            SortOrder = sortOrder;
            DataType = dataType;
            UpdatedAt = UtcTimestamps.Of(updatedAt);
            ParentId = parentId;
            Parent= parent;
            Children = children;
            Icon = "";
        }

        public ConstantsDTO(Constants data, bool includeChildren = true) : this(data, includeChildren, new HashSet<int>(), 0) { }

        private const int ParentDepthLimit = 512;

        private ConstantsDTO(Constants data, bool includeChildren, HashSet<int> visited, int parentDepth)
        {
            Id = data.Id;
            var alreadyVisited = !visited.Add(data.Id);
            Group = data.Group;
            Label = data.Label;
            Code = string.IsNullOrWhiteSpace(data.Code) ? data.Label : data.Code;
            Description = data.Description;
            DataType = data.DataType;
            SortOrder = data.SortOrder;
            UpdatedAt = UtcTimestamps.Of(data.UpdatedAt);
            ParentId = data.ParentId;
            Parent = !alreadyVisited && parentDepth < ParentDepthLimit && data.Parent != null
                ? new ConstantsDTO(data.Parent, includeChildren: false, new HashSet<int>(visited), parentDepth + 1)
                : null;
            Children = !alreadyVisited && includeChildren && data.Children != null && data.Children.Any()
                ? data.Children.Where(x => !visited.Contains(x.Id)).Select(x => new ConstantsDTO(x, includeChildren: true, new HashSet<int>(visited), 0)).ToList()
                : new List<ConstantsDTO>();
            Icon = "";
        }
    }
}