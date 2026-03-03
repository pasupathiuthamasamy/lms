window.razorpayFunctions = {
    openCheckout: function (options, dotNetHelper) {
        var rzp = new Razorpay({
            key: options.key,
            amount: options.amount,
            currency: options.currency,
            name: options.name,
            description: options.description,
            order_id: options.orderId,
            image: options.image,
            prefill: {
                name: options.prefillName,
                email: options.prefillEmail,
                contact: options.prefillContact
            },
            theme: {
                color: options.themeColor
            },
            handler: function (response) {
                dotNetHelper.invokeMethodAsync('OnPaymentSuccess', {
                    razorpayPaymentId: response.razorpay_payment_id,
                    razorpayOrderId: response.razorpay_order_id,
                    razorpaySignature: response.razorpay_signature
                });
            },
            modal: {
                ondismiss: function () {
                    dotNetHelper.invokeMethodAsync('OnPaymentCancelled');
                }
            }
        });
        rzp.open();
    }
};