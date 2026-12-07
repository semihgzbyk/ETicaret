$(document).on('click', '.js-add-to-cart', function (e) {
    e.preventDefault();

    var btn = $(this);
    var productId = btn.data('product-id');

    // Kart üzerindeki butonda adet 1, detay sayfasındaki ana butonda seçilen adet
    var quantity = btn.closest('.block2').length ? 1 : (parseInt($('#quantity').val()) || 1);

    $.post('/Cart/AddToCart', {
        productId: productId,
        quantity: quantity,
        __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').first().val()
    })
    .done(function (r) {
        if (r.requireLogin) {
            window.location.href = r.loginUrl;
            return;
        }
        if (r.success) {
            $('.js-cart-count').attr('data-notify', r.cartCount);
            swal('Sepete eklendi', r.message, 'success');
        } else {
            swal('Uyarı', r.message, 'warning');
        }
    })
    .fail(function () {
        swal('Hata', 'Bir sorun oluştu, tekrar deneyin.', 'error');
    });
});