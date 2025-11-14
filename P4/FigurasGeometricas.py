PI = 3.1415926535

def calcular_cuadrado(lado):
    return lado * lado, 4 * lado

def calcular_rectangulo(base, altura):
    return base * altura, 2 * (base + altura)

def calcular_circulo(radio):
    return PI * radio * radio, 2 * PI * radio

def mostrar_menu():
    print("--- Calculadora Geométrica ---")
    print("1. Cuadrado")
    print("2. Rectángulo")
    print("3. Círculo")
    print("4. Salir")
    print("----------------------------")
    return int(input("Ingrese su opción: "))

def figuras_geometricas():
    while True:
        opcion = mostrar_menu()
        print()
        if opcion == 1:
            lado = float(input("Ingrese el lado del cuadrado: "))
            area, perimetro = calcular_cuadrado(lado)
            print(f"Área: {area:.2f}")
            print(f"Perímetro: {perimetro:.2f}")
        elif opcion == 2:
            base = float(input("Ingrese la base del rectángulo: "))
            altura = float(input("Ingrese la altura del rectángulo: "))
            area, perimetro = calcular_rectangulo(base, altura)
            print(f"Área: {area:.2f}")
            print(f"Perímetro: {perimetro:.2f}")
        elif opcion == 3:
            radio = float(input("Ingrese el radio del círculo: "))
            area, perimetro = calcular_circulo(radio)
            print(f"Área: {area:.2f}")
            print(f"Perímetro: {perimetro:.2f}")
        elif opcion == 4:
            print("Saliendo del sistema... ¡Hasta pronto!")
            break
        else:
            print("¡Error! Opción no válida.")
        print()

figuras_geometricas()
