namespace PatriotsSocial.Core.Entities;

public interface IEntity
{
    string Id { get; set; }
    string _etag { get; set; }
}
