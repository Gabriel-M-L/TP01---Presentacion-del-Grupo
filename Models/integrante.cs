namespace TP1_Martinez_Waserman.Models;

public class Integrante
{
    private int DNI;
    private string nombre;
    private DateTime fechaNacimiento;
    private string dirFoto;
    private List<string> familiares;
    private List<string> intereses;

    public Integrante(int DNI, string nombre, DateTime fechaNacimiento, string dirFoto, List<string> familiares, List<string> intereses){
        this.DNI = DNI;
        this.nombre = nombre;
        this.fechaNacimiento = fechaNacimiento;
        this.dirFoto = dirFoto;
        this.familiares = familiares;
        this.intereses = intereses;
    }
    public string getNombre(){
        return nombre;
    }
    public string getDirFoto(){
        return dirFoto;
    }
    public int getDNI(){
        return DNI;
    }
}