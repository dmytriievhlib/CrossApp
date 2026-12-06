using System;

namespace Core.Domain;

public sealed class Reader
{
    private int _openLoans;

    public string Id { get; }
    public string Name { get; }
    public int OpenLoans => _openLoans;

    private Reader(
        string id,
        string name)
    {
        Id = id;
        Name = name;
    }

    public static Reader Create(
        string id,
        string name)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException(
                "Р†РґРµРЅС‚РёС„С–РєР°С‚РѕСЂ С‡РёС‚Р°С‡Р° РѕР±РѕРІ'СЏР·РєРѕРІРёР№",
                nameof(id));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(
                "Р†Рј'СЏ С‡РёС‚Р°С‡Р° РЅРµ РјРѕР¶Рµ Р±СѓС‚Рё РїРѕСЂРѕР¶РЅС–Рј",
                nameof(name));

        return new Reader(
            id.Trim(),
            name.Trim());
    }

    internal void AddLoan()
    {
        _openLoans++;
    }

    internal void CloseLoan()
    {
        if (_openLoans <= 0)
            throw new InvalidOperationException(
                "РЈ С‡РёС‚Р°С‡Р° РЅРµРјР°С” РІС–РґРєСЂРёС‚РёС… РІРёРґР°С‡");

        _openLoans--;
    }


    public override string ToString()
    {
        return $"{Id}: {Name}, РІС–РґРєСЂРёС‚РёС… РІРёРґР°С‡: {OpenLoans}";
    }
}
