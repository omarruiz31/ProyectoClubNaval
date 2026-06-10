using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoClubNaval
{
    internal class Enumeradores
    {
        public enum CargoPersona
        {
            SOCIO = 1,
            CAPITAN = 2,
            SOCIO_CAPITAN = 3
        }
    }

    public enum EstadoSalida
    {
        EN_PROCESO,
        FINALIZADA
    }

    /* public static void EnumToListBox(Type EnumType, ListControl TheListBox, bool ValorNumerico)
    {
        Array values = Enum.GetValues(EnumType);
        foreach(int value in values)
        {
            ComboBox item;
            string display = Enum.GetName(EnumType, value);
        }
    } */
}
