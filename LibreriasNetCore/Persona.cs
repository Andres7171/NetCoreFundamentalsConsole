using System;
using System.Collections.Generic;
using System.Text;

namespace LibreriasNetCore
{

    #region Enums


    public enum TipoGenero
    {
        Masculino=0,
        Femenino=1,
        Otro=2
    }


    public enum Paises
    {
        España,
        Francia,
        Alemania,
        Italia,
        Portugal
    }
    #endregion



    public class Persona
    {
        #region Propiedades

        private TipoGenero _Genero;
        public TipoGenero Genero
        {
            get { return this._Genero; }
            set 
            { 
                if (value < TipoGenero.Masculino || value > TipoGenero.Otro)
                {
                    throw new Exception("El genero no es valido");
                }
                else
                {
                    this._Genero = value;
                }       
            }
        }
        public Paises Pais { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }

        //Necesitamos una variable del mismo tipo que la propiedad
        //dicha variable siempre sera privada
        private int _Edad;
        public int Edad 
        {
            get {
                return this._Edad;
            }
            set
            {
                if (value < 0)
                {
                    throw new Exception("La edad no puede ser negativaa");   
                }
                else
                {
                    this._Edad = value;
                }               }                               

        }
        #endregion

        #region Metodos
        public string GetNombreCompleto()
        {
            return this.Nombre + " " + this.Apellidos;
        }

        //La forma no se puede repetir
        public string GetNombeCompleto(bool orden) 
        {
            return this.Apellidos + " " + this.Nombre;
        }

        public string GetNombreCompleto(int numero)
        {
            return this.Nombre + " " + this.Apellidos.ToUpper();
        }

        #endregion
    }
}
