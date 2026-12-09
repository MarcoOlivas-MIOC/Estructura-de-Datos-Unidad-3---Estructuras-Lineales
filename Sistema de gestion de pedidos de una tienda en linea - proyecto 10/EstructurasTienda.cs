// En ColaPedidos:
public Pedido CancelarPedido(int numero)
{
    if (frente == null) return null;
    if (frente.Datos.Numero == numero)
    {
        Pedido cancelado = frente.Datos;
        cancelado.Estado = "Cancelado";
        frente = frente.Siguiente;
        if (frente == null) final = null;
        return cancelado;
    }

    Nodo actual = frente;
    while (actual.Siguiente != null)
    {
        if (actual.Siguiente.Datos.Numero == numero)
        {
            Pedido cancelado = actual.Siguiente.Datos;
            cancelado.Estado = "Cancelado";
            if (actual.Siguiente == final) final = actual;
            actual.Siguiente = actual.Siguiente.Siguiente;
            return cancelado;
        }
        actual = actual.Siguiente;
    }
    return null;
}

// En ColaPrioridadPedidos:
public Pedido CancelarPedido(int numero)
{
    if (cabeza == null) return null;
    if (cabeza.Datos.Numero == numero)
    {
        Pedido cancelado = cabeza.Datos;
        cancelado.Estado = "Cancelado";
        cabeza = cabeza.Siguiente;
        return cancelado;
    }

    Nodo actual = cabeza;
    while (actual.Siguiente != null)
    {
        if (actual.Siguiente.Datos.Numero == numero)
        {
            Pedido cancelado = actual.Siguiente.Datos;
            cancelado.Estado = "Cancelado";
            actual.Siguiente = actual.Siguiente.Siguiente;
            return cancelado;
        }
        actual = actual.Siguiente;
    }
    return null;
}