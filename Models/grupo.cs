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
        List<string> familiares = new List<string>(){"Papa: Pepe.", "Mama: Juana.", "Hermano: Emi."};
        List<string> intereses = new List<string>(){"Caminar.", "Dormir.", "Comer.", "respirar."};
        integrantes.Add(1, new Integrante(1, "A", fechaNacimiento, "integrante0.jpg", familiares, intereses));

        fechaNacimiento = new DateTime(2010,07,09);
        familiares = new List<string>(){"Papa: Jorge.", "Mama: Ignacia.", "Hermano: Mijail."};
        intereses = new List<string>(){"Ninguno."};
        integrantes.Add(2, new Integrante(2, "B", fechaNacimiento, "integrante1.webp", familiares, intereses));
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