namespace Payments.API.Constants;

public class ErrorMessages
{
    public const string TransactionCannotBeNull = "Transaction bilgisi boş olamaz";
    public const string PaymentNotFound = "Ödeme bulunamadı";
    public const string PaymentAmountCanNotBeZero = "Ödeme tutarı sıfır olamaz";
    public const string ConfirmPaymentFailed = "Doğrulama Başarısız";
    public const string ExceptionOnPayment = "Ödeme sırasında bir hata oluştu";
    public const string ThreeDPaymentFailed = "3D güvenlik doğrulaması başarısız oldu. Lütfen bankanızla iletişime geçin veya başka bir kart deneyin";
    public const string Forbidden = "Bu işlemi yapmaya yetkiniz yok";

    public const string AytemizAccountNotFound = "Aytemiz Kullanıcısı bulunamadı.";
}