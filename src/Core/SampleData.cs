using Core.Domain;
using Core.Reports;

namespace Core;

public static class SampleData
{
    public static IReadOnlyList<Game> CreateGames() =>
    [
        Game.Create("G-1001", "RPG", "The Witcher 3: Wild Hunt", 2015, "CD Projekt Red"),
        Game.Create("G-1002", "RPG", "Baldur's Gate 3", 2023, "Larian Studios"),
        Game.Create("G-1003", "RPG", "Skyrim", 2011, "Bethesda"),
        Game.Create("G-1004", "RPG", "Disco Elysium", 2019, "ZA/UM"),
        Game.Create("G-1005", "RPG", "Mass Effect 2", 2010, "BioWare"),

        Game.Create("G-2001", "Action", "Cyberpunk 2077", 2020, "CD Projekt Red"),
        Game.Create("G-2002", "Action", "Red Dead Redemption 2", 2018, "Rockstar Games"),
        Game.Create("G-2003", "Action", "God of War Ragnarok", 2022, "Santa Monica Studio"),
        Game.Create("G-2004", "Action", "Half-Life 2", 2004, "Valve"),

        Game.Create("G-3001", "Strategy", "Civilization VI", 2016, "Firaxis Games"),
        Game.Create("G-3002", "Strategy", "StarCraft II", 2010, "Blizzard"),
        Game.Create("G-3003", "Strategy", "Frostpunk", 2018, "11 bit studios"),
        Game.Create("G-3004", "Strategy", "Factorio", 2020, "Wube Software"),

        Game.Create("G-4001", "Indie", "Hades", 2020, "Supergiant Games"),
        Game.Create("G-4002", "Indie", "Hollow Knight", 2017, "Team Cherry"),
        Game.Create("G-4003", "Indie", "Celeste", 2018, "Maddy Makes Games")
    ];
    public static IReadOnlyList<GameActivity> CreateActivities() =>
    [
        new("G-1001", "Проходження сюжету", 65),
        new("G-1002", "Кооператив із друзями", 42),
        new("G-2001", "Дослідження світу", 30),
        new("G-3004", "Будівництво бази", 110),
        new("G-4001", "Спідран", 18)
    ];
}