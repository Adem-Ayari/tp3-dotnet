using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson.Serialization.Serializers;

namespace tp1.Models
{
  /// <summary>
  /// Deserializes MongoDB _id whether stored as ObjectId, Int32, Int64, or String.
  /// </summary>
  public sealed class FlexibleIdSerializer : SerializerBase<string?>
  {
    public override string? Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
    {
      var reader = context.Reader;
      return reader.GetCurrentBsonType() switch
      {
        BsonType.ObjectId => reader.ReadObjectId().ToString(),
        BsonType.Int32 => reader.ReadInt32().ToString(),
        BsonType.Int64 => reader.ReadInt64().ToString(),
        BsonType.String => reader.ReadString(),
        BsonType.Null => ReadNull(reader),
        var other => throw new FormatException($"Type _id BSON inattendu : {other}")
      };
    }

    public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, string? value)
    {
      var writer = context.Writer;
      if (string.IsNullOrEmpty(value))
      {
        writer.WriteObjectId(ObjectId.GenerateNewId());
      }
      else if (ObjectId.TryParse(value, out var oid))
      {
        writer.WriteObjectId(oid);
      }
      else if (int.TryParse(value, out var intId))
      {
        writer.WriteInt32(intId);
      }
      else
      {
        writer.WriteString(value);
      }
    }

    private static string? ReadNull(MongoDB.Bson.IO.IBsonReader reader)
    {
      reader.ReadNull();
      return null;
    }
  }

  [BsonIgnoreExtraElements]
  public class Review
  {
    [BsonId]
    [BsonSerializer(typeof(FlexibleIdSerializer))]
    public string? Id { get; set; }

    public int? ReviewId { get; set; }

    public int CustomerId { get; set; }

    public int MovieId { get; set; }

    [Range(1, 5, ErrorMessage = "La note doit être comprise entre 1 et 5.")]
    [Display(Name = "Note")]
    public int Rating { get; set; }

    [Display(Name = "Commentaire")]
    public string? Comment { get; set; }

    [Display(Name = "Étiquettes")]
    public List<string>? Tags { get; set; }

    [Display(Name = "Contient un spoiler")]
    public bool? IsSpoiler { get; set; }

    [Display(Name = "Langue")]
    public string? Language { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
  }
}
