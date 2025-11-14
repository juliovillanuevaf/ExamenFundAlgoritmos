def calcular_monto_final():
    precio_producto = float(input("Ingrese el precio unitario del producto: "))
    cantidad_comprada = int(input("Ingrese la cantidad de unidades compradas: "))

    subtotal = precio_producto * cantidad_comprada
    igv_calculado = subtotal * 0.18
    total_a_pagar = subtotal + igv_calculado

    print("--- RESUMEN DE COMPRA ---")
    print("Subtotal:", subtotal)
    print("IGV (18%):", igv_calculado)
    print("Total a pagar:", total_a_pagar)

calcular_monto_final()
