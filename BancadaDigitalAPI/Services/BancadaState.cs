using BancadaDigitalAPI.Models;
namespace BancadaDigitalAPI.Services;
// Classe que será registada como Singleton (Uma única instância partilhada por toda a aplicação)
public class BancadaState
{
// Guarda sempre a ÚLTIMA leitura recebida do sensor
public EstadoBancada Atual { get; set; } = new EstadoBancada();
}