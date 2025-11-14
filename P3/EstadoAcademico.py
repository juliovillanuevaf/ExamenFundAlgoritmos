def estado_academico():
    nombre = input("Ingrese el nombre del estudiante (FIN para terminar): ")

    while nombre != "FIN":
        nota1 = float(input("Ingrese la primera nota: "))
        nota2 = float(input("Ingrese la segunda nota: "))
        nota3 = float(input("Ingrese la tercera nota: "))

        promedio = (nota1 + nota2 + nota3) / 3

        if 0 <= promedio <= 10:
            estado = "Desaprobado"
        elif 11 <= promedio <= 14:
            estado = "Recuperación"
        elif 15 <= promedio <= 20:
            estado = "Aprobado"
        else:
            estado = "Nota inválida"

        print(f"Hola {nombre}, tu estado es: {estado}\n")
        nombre = input("Ingrese el nombre del siguiente estudiante (FIN para terminar): ")

estado_academico()
