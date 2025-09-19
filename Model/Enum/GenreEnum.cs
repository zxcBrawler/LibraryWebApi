using System.ComponentModel;

namespace LibraryWebAPI.Model.Enum;

public enum GenreEnum
{
    [Description("Художественная литература")]
    Fiction,
    [Description("Нехудожественная литература")]
    Nonfiction,
    [Description("Детектив")]
    Mystery,
    [Description("Научная фантастика")]
    ScienceFiction,
    [Description("Фэнтези")]
    Fantasy,
    [Description("Любовный роман")]
    Romance,
    [Description("Ужасы")]
    Horror,
    [Description("Триллер")]
    Thriller,
    [Description("Исторический роман")]
    HistoricalFiction,
    [Description("Биография")]
    Biography,
    [Description("Литература для молодёжи")]
    YoungAdult,
    [Description("Детская литература")]
    Childrens,
    [Description("Поэзия")]
    Poetry,
    [Description("Графический роман")]
    GraphicNovel,
    [Description("Саморазвитие")]
    SelfHelp
}