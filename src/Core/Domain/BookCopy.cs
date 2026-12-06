using System;

namespace Core.Domain;

public sealed class BookCopy
{
    public string Id { get; }
    public string Title { get; }
    public bool IsIssued { get; private set; }

    private BookCopy(
        string id,
        string title)
    {
        Id = id;
        Title = title;
    }

    public static BookCopy Create(
        string id,
        string title)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException(
                "Р†РґРµРЅС‚РёС„С–РєР°С‚РѕСЂ РїСЂРёРјС–СЂРЅРёРєР° РѕР±РѕРІ'СЏР·РєРѕРІРёР№",
                nameof(id));

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException(
                "РќР°Р·РІР° РєРЅРёРіРё РЅРµ РјРѕР¶Рµ Р±СѓС‚Рё РїРѕСЂРѕР¶РЅСЊРѕСЋ",
                nameof(title));

        return new BookCopy(
            id.Trim(),
            title.Trim());
    }

    internal void Issue()
    {
        if (IsIssued)
            throw new InvalidOperationException(
                "РџСЂРёРјС–СЂРЅРёРє СѓР¶Рµ РІРёРґР°РЅРёР№");

        IsIssued = true;
    }

    internal void Return()
    {
        if (!IsIssued)
            throw new InvalidOperationException(
                "РџСЂРёРјС–СЂРЅРёРє РЅРµ Р±СѓРІ РІРёРґР°РЅРёР№");

        IsIssued = false;
    }


    public override string ToString()
    {
        return $"{Id}: {Title}, РІРёРґР°РЅРёР№: {IsIssued}";
    }
}
