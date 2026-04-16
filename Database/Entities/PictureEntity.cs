using System.ComponentModel.DataAnnotations.Schema;
using Database.Entities.Base;

namespace Database.Entities;

[Table("Picture")]
public class PictureEntity : BaseEntity
{
    public string Path { get; set; }
}