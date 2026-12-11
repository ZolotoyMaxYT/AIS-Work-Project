using Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shared
{
    public class UpdateModEventArgs : EventArgs
    {
        public string Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Author { get; set; }
        public EntityVersion? Version { get; set; }
        public int? Rank { get; set; }
        public string[]? Tags { get; set; }

        public UpdateModEventArgs(string id, string? name = null, string? description = null, string? author = null, EntityVersion? version = null, int? rank = null, string[]? tags = null)
        {
            Id = id;
            Name = name;
            Description = description;
            Author = author;
            Version = version;
            Rank = rank;
            Tags = tags;
        }
    }
}
