using System.Runtime.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using SilverBullet.Extras;
using Xunit;

public class JsonTests
{
    public interface IItem { int ItemId { get; } }
    [KnownType(typeof(Item))] public abstract class Parent { }
    public sealed class Item : Parent, IItem { public int ItemId { get; set; } }
    public sealed class PrivateModel
    {
        [JsonIncludePrivate] private int Value { get; set; }
        private int Other => 7;
        public int Read() => Value;
    }

    [Fact]
    public void NamingAndClone()
    {
        var item = new Item { ItemId = 3 };
        Assert.Equal("{\"itemId\":3}", item.SerializeCamelCase());
        Assert.Equal("{\"itemid\":3}", item.SerializeLowerCase());
        var clone = SerializerUtils.Clone(item);
        Assert.NotSame(item, clone);
        Assert.Equal(3, clone!.ItemId);
        Assert.Equal("{}", new Item().SerializeObject(SerializerUtils.GetJsonSerializerSettings()));
        Assert.True(SerializerUtils.GetJsonSerializerSettings(true).IsReadOnly);
    }

    [Fact]
    public void PrivateOptIn()
    {
        var options = new JsonSerializerOptions { TypeInfoResolver = new PrivateContractResolver() };
        var model = "{\"Value\":5}".DeserializeObject<PrivateModel>(options)!;
        Assert.Equal(5, model.Read());
        Assert.Equal("{}", model.SerializeObject());
        Assert.Equal("{\"Value\":5}", model.SerializeObject(options));
    }

    [Fact]
    public void AbstractConverterBindsOneImplementation()
    {
        var options = new JsonSerializerOptions { Converters = { new AbstractConverter<Item, Parent>() } };
        Parent value = new Item { ItemId = 17 };
        string json = JsonSerializer.Serialize(value, options);
        Assert.Equal("{\"ItemId\":17}", json);
        var restored = Assert.IsType<Item>(JsonSerializer.Deserialize<Parent>(json, options));
        Assert.Equal(17, restored.ItemId);
        Assert.Throws<ArgumentException>(() => new AbstractConverter<Parent, Parent>());
    }

    [Fact]
    public void InterfaceContract()
    {
        var options = new JsonSerializerOptions { Converters = { new InterfaceConverterFactory<IItem,Item>() } };
        var json = JsonSerializer.Serialize<IItem>(new Item { ItemId = 4 }, options);
        Assert.Equal(4, json.DeserializeObject<IItem>(options)!.ItemId);
    }

    [Fact]
    public void KnownContractsOnly()
    {
        var options = new JsonSerializerOptions { TypeInfoResolver = new DefaultJsonTypeInfoResolver { Modifiers = { KnownTypeConverter.Apply } } };
        var json = JsonSerializer.Serialize<Parent>(new Item { ItemId = 2 }, options);
        Assert.Equal(2, Assert.IsType<Item>(json.DeserializeObject<Parent>(options)).ItemId);
        Assert.Throws<JsonException>(() => "{\"$type\":\"Unknown\"}".DeserializeObject<Parent>(options));
    }

    [Fact]
    public void Dates()
    {
        var options = new JsonSerializerOptions { Converters = { new CustomDateTimeConverter { DateTimeFormat = "yyyyMMdd" } } };
        var day = new DateTime(2024,2,29);
        Assert.Equal("\"20240229\"", day.SerializeObject(options));
        Assert.Equal(day, day.SerializeObject(options).DeserializeObject<DateTime>(options));
    }

    [Fact]
    public void InvalidOrBlank()
    {
        Assert.Null(" ".DeserializeObject<Item>());
        Assert.Throws<JsonException>(() => "{".DeserializeObject<Item>());
    }
}
