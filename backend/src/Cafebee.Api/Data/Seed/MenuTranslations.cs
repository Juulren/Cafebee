using Cafebee.Api.Data.Configurations;
using Cafebee.Api.Models;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Cafebee.Api.Data.Seed;

/// <summary>
/// Spanish, Portuguese and French names and descriptions for the starting menu (issue #25),
/// keyed by the English name. Used by the seeder for new databases and by the AddTranslations
/// migration for databases that already have a menu. Staff can edit them in the dashboard.
/// </summary>
public static class MenuTranslations
{
    private static Dictionary<string, LocalizedText> T(
        string esName, string esDescription,
        string ptName, string ptDescription,
        string frName, string frDescription) => new()
    {
        ["es"] = new(esName, esDescription),
        ["pt"] = new(ptName, ptDescription),
        ["fr"] = new(frName, frDescription),
    };

    public static readonly IReadOnlyDictionary<string, Dictionary<string, LocalizedText>> Categories =
        new Dictionary<string, Dictionary<string, LocalizedText>>
        {
            ["Coffee"] = T(
                "Café", "Bebidas de espresso y métodos lentos con nuestra mezcla de la casa.",
                "Café", "Bebidas com espresso e métodos lentos com o nosso blend da casa.",
                "Café", "Boissons à base d'espresso et méthodes douces avec notre mélange maison."),
            ["Tea & Matcha"] = T(
                "Té y matcha", "Tés de hoja suelta, chai y matcha de grado ceremonial.",
                "Chá e matcha", "Chás em folha, chai e matcha de grau cerimonial.",
                "Thé et matcha", "Thés en vrac, chai et matcha de qualité cérémonielle."),
            ["Cold Drinks"] = T(
                "Bebidas frías", "Cafés helados, smoothies y jugos frescos.",
                "Bebidas geladas", "Cafés gelados, smoothies e sucos frescos.",
                "Boissons fraîches", "Cafés glacés, smoothies et jus frais."),
            ["Breakfast"] = T(
                "Desayunos", "Todo el día, preparados al momento.",
                "Café da manhã", "Servido o dia todo, feito na hora.",
                "Petit-déjeuner", "Servi toute la journée, préparé à la commande."),
            ["Bakery"] = T(
                "Panadería", "Horneado aquí cada mañana.",
                "Padaria", "Assado aqui toda manhã.",
                "Boulangerie", "Cuit sur place chaque matin."),
            ["Desserts"] = T(
                "Postres", "Algo dulce para acompañar tu café.",
                "Sobremesas", "Um docinho para acompanhar o seu café.",
                "Desserts", "Une douceur pour accompagner votre café."),
        };

    public static readonly IReadOnlyDictionary<string, Dictionary<string, LocalizedText>> Items =
        new Dictionary<string, Dictionary<string, LocalizedText>>
        {
            // Coffee
            ["Espresso"] = T(
                "Espresso", "Un doble shot aterciopelado de nuestra mezcla de la casa: granos de Colombia y Brasil con notas de cacao y caramelo.",
                "Espresso", "Uma dose dupla aveludada do nosso blend da casa: grãos da Colômbia e do Brasil com notas de cacau e caramelo.",
                "Espresso", "Un double espresso velouté de notre mélange maison : grains de Colombie et du Brésil aux notes de cacao et de caramel."),
            ["Americano"] = T(
                "Americano", "Doble espresso con agua caliente para una taza larga y suave.",
                "Americano", "Espresso duplo com água quente para uma xícara longa e suave.",
                "Américano", "Double espresso allongé d'eau chaude pour une tasse longue et douce."),
            ["Cappuccino"] = T(
                "Capuchino", "Partes iguales de espresso, leche vaporizada y espuma sedosa.",
                "Cappuccino", "Partes iguais de espresso, leite vaporizado e espuma sedosa.",
                "Cappuccino", "Espresso, lait chaud et mousse soyeuse à parts égales."),
            ["Café Latte"] = T(
                "Café latte", "Espresso con abundante leche vaporizada y una fina capa de microespuma.",
                "Café latte", "Espresso com bastante leite vaporizado e uma fina camada de microespuma.",
                "Café latte", "Espresso avec beaucoup de lait chaud et une fine couche de micro-mousse."),
            ["Flat White"] = T(
                "Flat white", "Un latte más intenso y cremoso, hecho con doble ristretto.",
                "Flat white", "Um latte mais intenso e cremoso, feito com ristretto duplo.",
                "Flat white", "Un latte plus corsé et crémeux, préparé avec un double ristretto."),
            ["Honey Bee Latte"] = T(
                "Latte Honey Bee", "Nuestra especialidad: espresso, leche vaporizada, miel de flores silvestres local y una pizca de canela.",
                "Latte Honey Bee", "Nossa assinatura: espresso, leite vaporizado, mel silvestre local e uma pitada de canela.",
                "Latte Honey Bee", "Notre signature : espresso, lait chaud, miel de fleurs sauvages local et une pincée de cannelle."),
            ["V60 Pour Over"] = T(
                "Filtrado V60", "Café de origen único preparado a mano. Pregunta al barista por el café del día.",
                "Coado V60", "Grãos de origem única preparados à mão. Pergunte ao barista sobre o café do dia.",
                "Filtre V60", "Café d'origine unique préparé à la main. Demandez au barista le café du jour."),
            ["Mocha"] = T(
                "Moca", "Espresso, chocolate amargo y leche vaporizada.",
                "Mocha", "Espresso, chocolate amargo e leite vaporizado.",
                "Moka", "Espresso, chocolat noir et lait chaud."),
            ["Cortado"] = T(
                "Cortado", "Partes iguales de espresso y leche tibia, servido en un vaso pequeño.",
                "Cortado", "Partes iguais de espresso e leite morno, servido em um copo pequeno.",
                "Cortado", "Espresso et lait tiède à parts égales, servi dans un petit verre."),
            ["Mexican Hot Chocolate"] = T(
                "Chocolate mexicano", "Chocolate amargo intenso con canela y un toque de chile, con espuma.",
                "Chocolate quente mexicano", "Chocolate amargo intenso com canela e um toque de pimenta, com espuma.",
                "Chocolat chaud mexicain", "Chocolat noir intense à la cannelle avec une pointe de piment, surmonté de mousse."),

            // Tea & Matcha
            ["Matcha Latte"] = T(
                "Matcha latte", "Matcha japonés de grado ceremonial batido con leche vaporizada.",
                "Matcha latte", "Matcha japonês de grau cerimonial batido com leite vaporizado.",
                "Matcha latte", "Matcha japonais de qualité cérémonielle fouetté avec du lait chaud."),
            ["Chai Tea Latte"] = T(
                "Chai latte", "Té negro cocido a fuego lento con cardamomo, jengibre, canela y clavo.",
                "Chai latte", "Chá preto cozido em fogo baixo com cardamomo, gengibre, canela e cravo.",
                "Chai latte", "Thé noir mijoté avec cardamome, gingembre, cannelle et clou de girofle."),
            ["Herbal Infusion"] = T(
                "Infusión de hierbas", "Manzanilla, menta o jamaica. Sin cafeína.",
                "Infusão de ervas", "Camomila, hortelã ou hibisco. Sem cafeína.",
                "Infusion", "Camomille, menthe ou hibiscus. Sans caféine."),

            // Cold drinks
            ["Iced Caramel Coffee"] = T(
                "Café helado con caramelo", "Cold brew con hielo, leche y caramelo hecho en casa.",
                "Café gelado com caramelo", "Cold brew com gelo, leite e caramelo caseiro.",
                "Café glacé au caramel", "Cold brew sur glace avec du lait et un caramel maison."),
            ["Iced Lemon Tea"] = T(
                "Té helado de limón", "Té negro agitado con limón fresco y un poco de azúcar de caña.",
                "Chá gelado de limão", "Chá preto batido com limão fresco e um pouco de açúcar de cana.",
                "Thé glacé au citron", "Thé noir frappé avec du citron frais et un peu de sucre de canne."),
            ["Cookies & Cream Frappé"] = T(
                "Frappé de galleta", "Café frappé con helado de vainilla y galletas de chocolate, con crema batida.",
                "Frappé de cookies", "Café batido com sorvete de baunilha e biscoitos de chocolate, com chantilly.",
                "Frappé cookies & crème", "Café mixé avec glace vanille et biscuits au chocolat, surmonté de chantilly."),
            ["Fresh Orange Juice"] = T(
                "Jugo de naranja natural", "Exprimido al momento con naranjas Valencia.",
                "Suco de laranja natural", "Espremido na hora com laranjas Valência.",
                "Jus d'orange pressé", "Pressé à la commande avec des oranges de Valence."),
            ["Strawberry Smoothie"] = T(
                "Smoothie de fresa", "Fresas, plátano, yogur y un toque de miel.",
                "Smoothie de morango", "Morangos, banana, iogurte e um fio de mel.",
                "Smoothie à la fraise", "Fraises, banane, yaourt et un filet de miel."),
            ["Iced Vanilla Latte"] = T(
                "Latte helado de vainilla", "Espresso con hielo, leche fría y jarabe de vainilla hecho en casa.",
                "Latte gelado de baunilha", "Espresso com gelo, leite gelado e xarope de baunilha caseiro.",
                "Latte glacé à la vanille", "Espresso sur glace avec du lait froid et un sirop de vanille maison."),
            ["Mint Lemonade"] = T(
                "Limonada con menta", "Limones frescos, hojas de menta y agua mineral.",
                "Limonada com hortelã", "Limões frescos, folhas de hortelã e água com gás.",
                "Limonade à la menthe", "Citrons frais, feuilles de menthe et eau pétillante."),
            ["Hibiscus Iced Tea"] = T(
                "Agua fresca de jamaica", "Flor de jamaica infusionada en frío con rodajas de naranja.",
                "Chá gelado de hibisco", "Flores de hibisco preparadas a frio com rodelas de laranja.",
                "Thé glacé à l'hibiscus", "Fleurs d'hibiscus acidulées infusées à froid avec des rondelles d'orange."),
            ["Brown Sugar Bubble Tea"] = T(
                "Bubble tea de azúcar morena", "Té negro con leche y perlas de tapioca cocidas en azúcar morena.",
                "Bubble tea de açúcar mascavo", "Chá preto com leite e pérolas de tapioca cozidas no açúcar mascavo.",
                "Bubble tea au sucre roux", "Thé noir au lait et perles de tapioca moelleuses cuites au sucre roux."),

            // Breakfast
            ["Sunny Egg Toast"] = T(
                "Tostada con huevo", "Huevo estrellado sobre pan de masa madre tostado con aguacate machacado y chile en hojuelas.",
                "Torrada com ovo", "Ovo frito sobre pão de fermentação natural tostado com abacate amassado e pimenta em flocos.",
                "Tartine à l'œuf", "Œuf au plat sur pain au levain grillé, avocat écrasé et piment en flocons."),
            ["Brioche French Toast"] = T(
                "Pan francés de brioche", "Brioche grueso, plátano, moras azules y miel de maple.",
                "Rabanada de brioche", "Brioche grosso, banana, mirtilos e xarope de bordo.",
                "Pain perdu brioché", "Brioche épaisse, banane, myrtilles et sirop d'érable."),
            ["Blueberry Pancakes"] = T(
                "Hot cakes con moras azules", "Una torre de hot cakes esponjosos con moras azules, plátano y miel.",
                "Panquecas de mirtilo", "Uma pilha de panquecas fofinhas com mirtilos, banana e mel.",
                "Pancakes aux myrtilles", "Une pile de pancakes moelleux avec myrtilles, banane et miel."),
            ["Berry Yogurt Parfait"] = T(
                "Parfait de yogur y frutos rojos", "Yogur griego, fresas y granola de la casa.",
                "Parfait de iogurte e frutas vermelhas", "Iogurte grego, morangos e granola da casa.",
                "Parfait yaourt et fruits rouges", "Yaourt grec, fraises et granola maison."),
            ["Avocado Toast"] = T(
                "Tostada de aguacate", "Aguacate machacado sobre pan de centeno con semillas, huevos tibios y limón.",
                "Torrada de abacate", "Abacate amassado no pão de centeio com sementes, ovos cozidos moles e limão.",
                "Tartine à l'avocat", "Avocat écrasé sur pain de seigle aux graines, œufs mollets et citron vert."),
            ["Belgian Waffles"] = T(
                "Waffles belgas", "Waffles crujientes con moras azules frescas y miel de maple.",
                "Waffles belgas", "Waffles crocantes com mirtilos frescos e xarope de bordo.",
                "Gaufres belges", "Gaufres croustillantes aux myrtilles fraîches et sirop d'érable."),
            ["Ham & Cheese Panini"] = T(
                "Panini de jamón y queso", "Ciabatta tostada con jamón, gruyère fundido y mostaza Dijon.",
                "Panini de presunto e queijo", "Ciabatta tostada com presunto, gruyère derretido e mostarda Dijon.",
                "Panini jambon-fromage", "Ciabatta grillée au jambon, gruyère fondu et moutarde de Dijon."),
            ["Açaí Bowl"] = T(
                "Bowl de açaí", "Açaí licuado con plátano, con granola, frutos rojos y semillas de chía.",
                "Tigela de açaí", "Açaí batido com banana, coberto com granola, frutas vermelhas e sementes de chia.",
                "Bol d'açaï", "Açaï mixé avec de la banane, garni de granola, de fruits rouges et de graines de chia."),
            ["Garden Buddha Bowl"] = T(
                "Buddha bowl de la huerta", "Garbanzos, camote asado, aguacate, hojas verdes y aderezo de tahini.",
                "Buddha bowl da horta", "Grão-de-bico, batata-doce assada, abacate, folhas verdes e molho de tahine.",
                "Buddha bowl du jardin", "Pois chiches, patate douce rôtie, avocat, jeunes pousses et sauce tahini."),

            // Bakery
            ["Butter Croissant"] = T(
                "Cuernito de mantequilla", "Hojaldrado, dorado y hecho con mantequilla francesa.",
                "Croissant de manteiga", "Folhado, dourado e feito com manteiga francesa.",
                "Croissant pur beurre", "Feuilleté, doré et préparé au beurre français."),
            ["Seeded Rye Loaf"] = T(
                "Pan de centeno con semillas", "Una hogaza entera de centeno oscuro con semillas de girasol y linaza, para llevar a casa.",
                "Pão de centeio com sementes", "Um pão inteiro de centeio escuro com sementes de girassol e linhaça, para levar para casa.",
                "Pain de seigle aux graines", "Une miche entière de seigle noir aux graines de tournesol et de lin, à emporter."),
            ["Chocolate Chip Cookies"] = T(
                "Galletas con chispas de chocolate", "Bordes crujientes, centro suave y dos tipos de chocolate.",
                "Cookies com gotas de chocolate", "Bordas crocantes, centro macio e dois tipos de chocolate.",
                "Cookies aux pépites de chocolat", "Bords croustillants, cœur moelleux, deux sortes de chocolat."),
            ["Sprinkle Donut"] = T(
                "Dona con chispas de colores", "Dona de brioche con glaseado de chocolate y chispas de colores.",
                "Donut com granulado colorido", "Donut de brioche com cobertura de chocolate e granulado colorido.",
                "Beignet aux vermicelles", "Beignet brioché glacé au chocolat et vermicelles multicolores."),
            ["Cinnamon Roll"] = T(
                "Rol de canela", "Brioche suave enrollado con azúcar y canela y glaseado de vainilla.",
                "Rolinho de canela", "Brioche macio enrolado com açúcar e canela e cobertura de baunilha.",
                "Roulé à la cannelle", "Brioche moelleuse roulée au sucre-cannelle et glaçage à la vanille."),
            ["French Macarons"] = T(
                "Macarons franceses", "Seis macarons de almendra: frambuesa, pistache, limón, vainilla, rosa y chocolate.",
                "Macarons franceses", "Seis macarons de amêndoa: framboesa, pistache, limão, baunilha, rosa e chocolate.",
                "Macarons", "Six macarons aux amandes : framboise, pistache, citron, vanille, rose et chocolat."),

            // Desserts
            ["Classic Tiramisu"] = T(
                "Tiramisú clásico", "Soletas bañadas en nuestro espresso, en capas con crema de mascarpone.",
                "Tiramisù clássico", "Biscoitos champanhe embebidos no nosso espresso, em camadas com creme de mascarpone.",
                "Tiramisu classique", "Biscuits à la cuillère imbibés de notre espresso, en couches avec une crème au mascarpone."),
            ["Fudge Brownie"] = T(
                "Brownie", "Denso, húmedo y hecho con chocolate amargo al 70 %.",
                "Brownie", "Denso, molhadinho e feito com chocolate 70 % cacau.",
                "Brownie fondant", "Dense, fondant et préparé avec du chocolat noir à 70 %."),
            ["Triple Chocolate Cake"] = T(
                "Pastel triple chocolate", "Bizcocho de chocolate, ganache de chocolate y cobertura de chocolate.",
                "Bolo três chocolates", "Pão de ló de chocolate, ganache de chocolate e calda de chocolate.",
                "Gâteau triple chocolat", "Génoise au chocolat, ganache au chocolat et coulis de chocolat."),
            ["Raspberry Cream Cake"] = T(
                "Pastel de frambuesa", "Bizcocho ligero con frambuesas frescas y crema de pistache.",
                "Bolo de framboesa", "Pão de ló leve com framboesas frescas e creme de pistache.",
                "Gâteau à la framboise", "Génoise légère aux framboises fraîches et crème à la pistache."),
            ["Funfetti Celebration Cake"] = T(
                "Pastel de confeti", "Bizcocho de vainilla con confeti y betún de fresa.",
                "Bolo confete", "Bolo de baunilha com confeitos e creme de manteiga de morango.",
                "Gâteau confettis", "Génoise vanille aux confettis et crème au beurre à la fraise."),
            ["Chocolate Truffles"] = T(
                "Trufas de chocolate", "Una caja de seis trufas hechas a mano, espolvoreadas con cacao.",
                "Trufas de chocolate", "Uma caixa com seis trufas enroladas à mão e polvilhadas com cacau.",
                "Truffes au chocolat", "Une boîte de six truffes roulées à la main et saupoudrées de cacao."),
            ["New York Cheesecake"] = T(
                "Pay de queso estilo Nueva York", "Pay de queso horneado y cremoso sobre base de galleta.",
                "Cheesecake Nova York", "Cheesecake assado e cremoso sobre base de biscoito.",
                "Cheesecake new-yorkais", "Cheesecake cuit et crémeux sur une base de biscuits."),
            ["Lemon Meringue Pie"] = T(
                "Pay de limón con merengue", "Crema ácida de limón bajo merengue italiano tostado.",
                "Torta de limão com merengue", "Creme de limão azedinho sob merengue italiano tostado.",
                "Tarte au citron meringuée", "Crème de citron acidulée sous une meringue italienne dorée."),
            ["Honey Cake"] = T(
                "Pastel de miel", "Nuestro pastel de capas inspirado en las abejas: bizcocho de miel, crema batida y miel de flores silvestres.",
                "Bolo de mel", "Nosso bolo em camadas inspirado nas abelhas: massa de mel, chantilly e mel silvestre.",
                "Gâteau au miel", "Notre gâteau à étages inspiré des abeilles : génoise au miel, crème fouettée et miel de fleurs sauvages."),
            ["Mint Chocolate Cupcake"] = T(
                "Cupcake de chocolate y menta", "Cupcake de chocolate amargo con betún de menta fresca.",
                "Cupcake de chocolate com hortelã", "Cupcake de chocolate amargo com cobertura de hortelã fresca.",
                "Cupcake chocolat-menthe", "Cupcake au chocolat noir et glaçage à la menthe fraîche."),
            ["Classic Apple Pie"] = T(
                "Pay de manzana clásico", "Manzanas con canela bajo una costra enrejada de mantequilla. Pídelo tibio.",
                "Torta de maçã clássica", "Maçãs com canela sob uma massa amanteigada em treliça. Peça quentinha.",
                "Tarte aux pommes classique", "Pommes à la cannelle sous une pâte en croisillons au beurre. Demandez-la tiède."),
        };

    /// <summary>Fills in translations on databases that already have the menu. SQLite and PostgreSQL.</summary>
    public static void Apply(MigrationBuilder migrationBuilder)
    {
        foreach (var (name, translations) in Categories)
            migrationBuilder.Sql(Update("Categories", name, translations));
        foreach (var (name, translations) in Items)
            migrationBuilder.Sql(Update("MenuItems", name, translations));
    }

    private static string Update(string table, string name, Dictionary<string, LocalizedText> translations) =>
        $"""UPDATE "{table}" SET "Translations" = {Text(TranslationsConversion.Serialize(translations))} WHERE "Name" = {Text(name)};""";

    private static string Text(string value) => $"'{value.Replace("'", "''")}'";
}
