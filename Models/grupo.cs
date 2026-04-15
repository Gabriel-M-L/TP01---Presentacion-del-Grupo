namespace TP1_Martinez_Waserman.Models;

public class  Grupo
{
    Dictionary<int, Integrante> integrantes;

    public Grupo(){
        integrantes = new Dictionary<int, Integrante>();
        cargaDatosManual();
    }

    public void cargaDatosManual(){
        DateTime fechaNacimiento = new DateTime(2009,02,25);
        List<string> familiares = new List<string>(){"papa: pepe", "mama: juana", "hermano: emi"};
        List<string> intereses = new List<string>(){"caminar", "dormir", "comer", "respirar"};
        integrantes.Add(1, new Integrante(1, "a", fechaNacimiento, "integrante0.jpg", familiares, intereses));

        fechaNacimiento = new DateTime(2010,07,09);
        familiares = new List<string>(){"papa: jorge", "mama: ignacia", "hermano: mijail"};
        intereses = new List<string>(){"ninguno"};
        integrantes.Add(2, new Integrante(2, "b", fechaNacimiento, "integrante1.webp", familiares, intereses));
    }
    public Integrante getIntegrante(int DNI){
        Integrante integrante = null;
        if(integrantes.ContainsKey(DNI)){
            integrante = integrantes[DNI];
        }
        return integrante;
    }

    public Dictionary<int, Integrante> devolverIntegrantes(){
        return integrantes;
    }
}