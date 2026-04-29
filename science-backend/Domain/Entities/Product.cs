using Domain.CommonEntities;

namespace Domain.Entities;

public class Product : ISoftDelete, ICreationAudited, IModificationAudited, IDeletionAudited
{
    private Product(Guid id, string name, string description, int price)
    {
        Id = id;
        Name = name;
        Description = description;
        Price = price;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public int Price { get; private set; }

    public bool IsDeleted { get; set; }
    public DateTime? CreatedDate { get; set; }
    public Guid? CreatedUserId { get; set; }
    public DateTime? LastModifiedDate { get; set; }
    public Guid? LastModifiedUserId { get; set; }
    public DateTime? DeletedDate { get; set; }
    public Guid? DeletedUserId { get; set; }


    public static Product Create(string name, string description, int price)
    {

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required.", nameof(description));

        if (price <= 0)
            throw new ArgumentException("Price must be greater than zero.", nameof(price));


        return new Product(
            Guid.NewGuid(),
            name,
            description,
            price
        );
    }

    public void Update(string name, string description, int price)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Title is required.", nameof(name));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required.", nameof(description));

        if (price <= 0)
            throw new ArgumentException("Price must be greater than zero.", nameof(price));

        Name = name;
        Description = description;
        Price = price;
    }
}