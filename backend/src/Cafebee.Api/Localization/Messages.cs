using System.Globalization;

namespace Cafebee.Api.Localization;

/// <summary>
/// Messages the API sends to people (business rules, errors), in the request's language.
/// The English text is the key: Messages.Get("'{0}' is sold out right now.", name).
/// Unknown keys and English requests return the English text.
/// </summary>
public static class Messages
{
    public static string Get(string english, params object?[] args)
    {
        var template = english;
        var lang = Language.Current;
        if (lang != Language.Default && Catalog.TryGetValue(english, out var translations) &&
            translations.TryGetValue(lang, out var translated))
            template = translated;

        return args.Length == 0 ? template : string.Format(CultureInfo.CurrentCulture, template, args);
    }

    /// <summary>Order and reservation statuses as people read them.</summary>
    public static string Status(Enum status) => Get(status.ToString());

    private static Dictionary<string, string> T(string es, string pt, string fr) =>
        new() { ["es"] = es, ["pt"] = pt, ["fr"] = fr };

    private static readonly Dictionary<string, Dictionary<string, string>> Catalog = new()
    {
        // Orders and stock
        ["'{0}' is sold out right now."] = T(
            "«{0}» está agotado por ahora.",
            "«{0}» está esgotado no momento.",
            "« {0} » est épuisé pour le moment."),
        ["Only {0} '{1}' left. Please lower the quantity."] = T(
            "Solo quedan {0} de «{1}». Baja la cantidad, por favor.",
            "Restam apenas {0} de «{1}». Diminua a quantidade, por favor.",
            "Il ne reste que {0} « {1} ». Merci de réduire la quantité."),
        ["Quantity must be between 1 and 20."] = T(
            "La cantidad debe estar entre 1 y 20.",
            "A quantidade deve estar entre 1 e 20.",
            "La quantité doit être comprise entre 1 et 20."),
        ["An order cannot go from {0} to {1}."] = T(
            "Un pedido no puede pasar de «{0}» a «{1}».",
            "Um pedido não pode passar de «{0}» para «{1}».",
            "Une commande ne peut pas passer de « {0} » à « {1} »."),
        ["Only pending orders can be edited. This order is {0}."] = T(
            "Solo se pueden editar pedidos pendientes. Este pedido está: {0}.",
            "Só é possível editar pedidos pendentes. Este pedido está: {0}.",
            "Seules les commandes en attente peuvent être modifiées. Cette commande est : {0}."),
        ["Menu item {0} does not exist."] = T(
            "El producto {0} no existe.",
            "O item {0} não existe.",
            "L'article {0} n'existe pas."),
        ["Stock can't be negative."] = T(
            "El stock no puede ser negativo.",
            "O estoque não pode ser negativo.",
            "Le stock ne peut pas être négatif."),

        // Reservations
        ["A cancelled reservation cannot be confirmed."] = T(
            "Una reservación cancelada no se puede confirmar.",
            "Uma reserva cancelada não pode ser confirmada.",
            "Une réservation annulée ne peut pas être confirmée."),
        ["A reservation cannot go back to Pending."] = T(
            "Una reservación no puede volver a «Pendiente».",
            "Uma reserva não pode voltar para «Pendente».",
            "Une réservation ne peut pas revenir à « En attente »."),
        ["That time has already passed. Please choose a time in the future."] = T(
            "Esa hora ya pasó. Elige una hora futura, por favor.",
            "Esse horário já passou. Escolha um horário futuro, por favor.",
            "Cet horaire est déjà passé. Merci de choisir un horaire à venir."),
        ["Bookings open {0} days ahead."] = T(
            "Las reservaciones abren con {0} días de anticipación.",
            "As reservas abrem com {0} dias de antecedência.",
            "Les réservations ouvrent {0} jours à l'avance."),
        ["We take bookings between {0} and {1}."] = T(
            "Aceptamos reservaciones entre las {0} y las {1}.",
            "Aceitamos reservas entre {0} e {1}.",
            "Nous prenons les réservations entre {0} et {1}."),
        ["We're fully booked at that time. Please try another hour."] = T(
            "Estamos llenos a esa hora. Prueba con otro horario, por favor.",
            "Estamos lotados nesse horário. Tente outro horário, por favor.",
            "Nous sommes complets à cette heure-là. Merci d'essayer un autre créneau."),
        ["We only have room for {0} more guests at that time. Please try another hour."] = T(
            "A esa hora solo hay lugar para {0} personas más. Prueba con otro horario, por favor.",
            "Nesse horário só há lugar para mais {0} pessoas. Tente outro horário, por favor.",
            "À cette heure-là, il ne reste de la place que pour {0} personnes. Merci d'essayer un autre créneau."),

        // Menu and categories
        ["'{0}' still has menu items. Move or delete them first."] = T(
            "«{0}» todavía tiene productos. Muévelos o elimínalos primero.",
            "«{0}» ainda tem itens. Mova ou exclua-os primeiro.",
            "« {0} » contient encore des articles. Déplacez-les ou supprimez-les d'abord."),
        ["A category called '{0}' already exists."] = T(
            "Ya existe una categoría llamada «{0}».",
            "Já existe uma categoria chamada «{0}».",
            "Une catégorie nommée « {0} » existe déjà."),
        ["'{0}' appears in past orders, so it can't be deleted. Mark it as unavailable instead."] = T(
            "«{0}» aparece en pedidos anteriores, así que no se puede eliminar. Márcalo como no disponible.",
            "«{0}» aparece em pedidos anteriores, então não pode ser excluído. Marque-o como indisponível.",
            "« {0} » figure dans d'anciennes commandes et ne peut pas être supprimé. Marquez-le plutôt comme indisponible."),
        ["Category {0} does not exist."] = T(
            "La categoría {0} no existe.",
            "A categoria {0} não existe.",
            "La catégorie {0} n'existe pas."),

        // Reviews
        ["Rating must be between 1 and 5 stars."] = T(
            "La calificación debe ser de 1 a 5 estrellas.",
            "A avaliação deve ser de 1 a 5 estrelas.",
            "La note doit être comprise entre 1 et 5 étoiles."),

        // Not found
        ["{0} '{1}' was not found."] = T("No se encontró {0} «{1}».", "{0} «{1}» não foi encontrado.", "{0} « {1} » introuvable."),
        ["Category"] = T("la categoría", "Categoria", "Catégorie"),
        ["Menu item"] = T("el producto", "Item", "Article"),
        ["Order"] = T("el pedido", "Pedido", "Commande"),
        ["Reservation"] = T("la reservación", "Reserva", "Réservation"),
        ["Review"] = T("la reseña", "Avaliação", "Avis"),
        ["Message"] = T("el mensaje", "Mensagem", "Message"),

        // Statuses
        ["Pending"] = T("Pendiente", "Pendente", "En attente"),
        ["Preparing"] = T("En preparación", "Em preparo", "En préparation"),
        ["Ready"] = T("Listo", "Pronto", "Prête"),
        ["Completed"] = T("Entregado", "Entregue", "Récupérée"),
        ["Cancelled"] = T("Cancelado", "Cancelado", "Annulée"),
        ["Confirmed"] = T("Confirmada", "Confirmada", "Confirmée"),

        // Error titles
        ["Not found"] = T("No encontrado", "Não encontrado", "Introuvable"),
        ["Request not allowed"] = T("Solicitud no permitida", "Solicitação não permitida", "Demande refusée"),
        ["Conflict"] = T("Conflicto", "Conflito", "Conflit"),
        ["Something went wrong"] = T("Algo salió mal", "Algo deu errado", "Un problème est survenu"),
        ["An unexpected error occurred. Please try again."] = T(
            "Ocurrió un error inesperado. Inténtalo de nuevo.",
            "Ocorreu um erro inesperado. Tente novamente.",
            "Une erreur inattendue s'est produite. Merci de réessayer."),
        ["Unauthorized"] = T("No autorizado", "Não autorizado", "Non autorisé"),
        ["This action is for staff only. Send a valid {0} header."] = T(
            "Esta acción es solo para el personal. Envía un encabezado {0} válido.",
            "Esta ação é só para a equipe. Envie um cabeçalho {0} válido.",
            "Cette action est réservée au personnel. Envoyez un en-tête {0} valide."),
    };
}
