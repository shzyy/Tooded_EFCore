namespace Tooded_EFCore;

internal static class RimiLisatooted
{
    public static Toode[] UuedTooted() => new Toode[]
    {
        // Joogid — напитки
        ToodeRimist(168319, "Apelsinimahl viljalihaga Don Simon 2l", 5.99m, 1),
        ToodeRimist(812378, "Mahlajook Rimi multipuuvilja 200ml", 0.36m, 1),
        ToodeRimist(812630, "Õunamahlajook Rimi 200ml", 0.36m, 1),
        ToodeRimist(154924, "Mahlajook multipuuvilja Aura Fresh 2l", 2.29m, 1),
        ToodeRimist(103603, "Ploominektar Aura 1l", 1.65m, 1),
        ToodeRimist(807931, "Apelsinimahl 100% Selection by Rimi 1l", 3.09m, 1),
        ToodeRimist(801009, "Nektar multi Rimi 1l", 1.29m, 1),
        ToodeRimist(801015, "Mahl tomati Rimi 1l", 1.49m, 1),
        ToodeRimist(803334, "Mahlajook segumarja Rimi 1l", 1.29m, 1),
        ToodeRimist(1373691, "Granaatõunamahl Rimi 1l", 2.69m, 1),

        // Puu- ja köögiviljad — фрукты и ягоды в упаковках
        ToodeRimist(974977, "Mustikad Rimi 400g", 8.99m, 2),
        ToodeRimist(904820, "Kultuurmustikad Rimi 125g", 3.59m, 2),
        ToodeRimist(988086, "Vaarikad 225g", 6.99m, 2),
        ToodeRimist(214631, "Maasikad, 1kl 250g", 5.99m, 2),
        ToodeRimist(904709, "Põldmarjad Rimi 125g", 5.99m, 2),
        ToodeRimist(983556, "Marja duo mix 250g", 7.99m, 2),
        ToodeRimist(283380, "Kiivi Gold pakitud 2kl, 500g", 2.79m, 2),
        ToodeRimist(298041, "Mandariin Sinfonia 1kl Rimi 1,5kg", 3.99m, 2),
        ToodeRimist(970831, "Sidrun Eureka pakitud 1kl 500g", 2.19m, 2),
        ToodeRimist(276662, "Füüsal 100g", 2.39m, 2),

        // Maiustused — сладости
        ToodeRimist(136680, "Tume šokolaad 56% Kalev Bitter 100g", 2.69m, 3),
        ToodeRimist(101019, "Piimašokolaad Kinder Country 23,5g", 0.69m, 3),
        ToodeRimist(802407, "Piimašokolaad Poesia 100g", 0.87m, 3),
        ToodeRimist(103702, "Piimašokolaad piimatäidisega Kinder 100g", 2.49m, 3),
        ToodeRimist(1022158, "Piimašokolaad Karl Fazer 180g", 5.29m, 3),
        ToodeRimist(190766, "Tume šokolaad 87% Kalev Bitter 100g", 2.69m, 3),
        ToodeRimist(101376, "Piimašokolaad Fazer Geisha 100g", 2.55m, 3),
        ToodeRimist(180214, "Kakaobatoon piimakreemi Kinder Delice 39g", 0.99m, 3),
        ToodeRimist(152442, "Šokolaadibatoon Fazer Geisha 37g", 0.99m, 3),
        ToodeRimist(132289, "Valge šokolaad Kinder Bueno 39g", 1.29m, 3),
        ToodeRimist(129026, "Piimašokolaad Kalev Anneke 100g", 2.69m, 3)
    };

    private static Toode ToodeRimist(int kood, string nimetus, decimal hind, int kategooriaId)
    {
        return new Toode
        {
            Id = -kood,
            Toodenimetus = nimetus,
            Hind = hind,
            Kogus = 20,
            KategooriaId = kategooriaId,
            Pilt = $"rimi-{kood}.jpg"
        };
    }
}