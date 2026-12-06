using System;



namespace Core.Domain;

public sealed class Product
{
    private int _quantity;

    public string Id { get; }
    public string Sku { get; }
    public string Name { get; }
    public string Unit { get; }
    public int Quantity => _quantity;

    private Product(
        string id,
        string sku,
        string name,
        string unit,
        int quantity)
    {
        Id = id;
        Sku = sku;
        Name = name;
        Unit = unit;
        _quantity = quantity;
    }

    // Р„РґРёРЅРёР№ СЃРїРѕСЃС–Р± СЃС‚РІРѕСЂРёС‚Рё С‚РѕРІР°СЂ:
    // СѓСЃС– РїРµСЂРµРІС–СЂРєРё РІРёРєРѕРЅСѓСЋС‚СЊСЃСЏ РґРѕ СЃС‚РІРѕСЂРµРЅРЅСЏ РѕР±'С”РєС‚Р°.
    public static Product Create(
        string id,
        string sku,
        string name,
        string unit,
        int quantity)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException(
                "Р†РґРµРЅС‚РёС„С–РєР°С‚РѕСЂ РѕР±РѕРІ'СЏР·РєРѕРІРёР№",
                nameof(id));

        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException(
                "SKU РЅРµ РјРѕР¶Рµ Р±СѓС‚Рё РїРѕСЂРѕР¶РЅС–Рј",
                nameof(sku));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "РќР°Р·РІР° РЅРµ РјРѕР¶Рµ Р±СѓС‚Рё РїРѕСЂРѕР¶РЅСЊРѕСЋ",
                nameof(name));

        if (quantity < 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                quantity,
                "РџРѕС‡Р°С‚РєРѕРІРёР№ Р·Р°Р»РёС€РѕРє РЅРµ РјРѕР¶Рµ Р±СѓС‚Рё РІС–Рґ'С”РјРЅРёРј");

        return new Product(
            id.Trim(),
            sku.Trim().ToUpperInvariant(),
            name.Trim(),
            unit.Trim(),
            quantity);
    }

    public void RegisterArrival(int amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(amount),
                amount,
                "РљС–Р»СЊРєС–СЃС‚СЊ РїСЂРёС…РѕРґСѓ РјР°С” Р±СѓС‚Рё Р±С–Р»СЊС€РѕСЋ Р·Р° РЅСѓР»СЊ");

        _quantity += amount;
    }

    public void Issue(int amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(amount),
                amount,
                "РљС–Р»СЊРєС–СЃС‚СЊ РІРёРґР°С‡С– РјР°С” Р±СѓС‚Рё Р±С–Р»СЊС€РѕСЋ Р·Р° РЅСѓР»СЊ");

        if (amount > _quantity)
            throw new InvalidOperationException(
                $"РќРµ РјРѕР¶РЅР° РІРёРґР°С‚Рё {amount}: " +
                $"Р·Р°Р»РёС€РѕРє {Sku} = {_quantity}");

        _quantity -= amount;
    }

    public override string ToString()
    {
        return $"{Id} [{Sku}] {Name} вЂ” {Quantity} {Unit}";
    }
}
