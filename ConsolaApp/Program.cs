// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

//Alumnos alumnos = new Alumnos();
Instructores instruc= new Instructores();
//TiposSalones tiposalones =new TiposSalones();

//TiposSalones.Alumnos=new list<Alumnos>();
//persona.Alumnos.add=(new Alumnos(){Cedula=1, Nombre= "Carlos", DateTime= DateTime.now})

instruc.Cedula= 2
instruc.Nombre= "Juan"
Instruc.TipoDClase= "Danza arabe"





public class TiposSalones
{
    public int Id;
    public string? Nombre;
    public string? BaileDedic;
    

    public List<Alumnos>? Alumnos;
}

public class Sede{

    public int Id;
    public string? NombreSede;
    public string? ubicacion;


}

public class Instructores {

    public int Cedula;
    public string? Nombre;
    public int TipoDClase;
    


}
public class Alumnos{

    public int Cedula;
    public string? Nombre;
    public DateTime FechasInicioC;


}