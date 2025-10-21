using ProjetoCelular.Models;

namespace ProjetoCelular;

public class Program
{
    static void Main(string[] args)
    {
        var iphone = new Iphone("21 968134291", "Iphone 17 Pro Max", "552342", 250);
        var nokia = new Nokia("21 95524293", "Nokia Tijolao", "87329", 5);
        
        iphone.InstalarAplicativo("Free Fire");
        nokia.InstalarAplicativo("Jogo da Cobrinha");
        
        iphone.ReceberLigacao();
        iphone.Ligar();
        
        nokia.ReceberLigacao();
        nokia.Ligar();
    }
}