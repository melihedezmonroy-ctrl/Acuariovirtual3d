# Acuario Virtual 3D

## Descripción general

Acuario Virtual 3D es un proyecto desarrollado para la materia de Graficación por Computadora, que consiste en una aplicación interactiva con fines educativos y recreativos.

El proyecto permite al usuario realizar un recorrido virtual en primera persona por cuatro salas temáticas, en las cuales se presentan diferentes especies acuáticas mediante modelos tridimensionales, animaciones, peceras, iluminación, elementos decorativos y carteles informativos.

El entorno fue desarrollado en Unity, utilizando técnicas de modelado tridimensional, transformaciones geométricas, materiales, iluminación, animación y sistemas de partículas. Los comportamientos de los objetos y la interacción del usuario fueron implementados mediante scripts en C#.


## Características principales

- Entorno virtual completamente tridimensional.
- Menú principal con opciones para iniciar y salir.
- Navegación en primera persona mediante teclado y ratón.
- Cuatro salas temáticas conectadas entre sí.
- Recorrido circular por las instalaciones.
- Modelado tridimensional de especies acuáticas.
- Animaciones de peces, medusas y tortugas.
- Peceras con materiales transparentes.
- Sistemas de partículas para representar burbujas.
- Iluminación artificial y elementos luminosos.
- Detección de colisiones con los elementos del escenario.
- Carteles informativos y recursos educativos.
- Aplicación ejecutable para Windows.

## Tecnologías utilizadas

| Tecnología | Descripción |
|---|---|
| Unity 6.3 LTS (6000.3.28f1) | Motor utilizado para el desarrollo del entorno tridimensional. |
| C# | Lenguaje de programación utilizado para implementar los comportamientos del sistema. |
| Unity Hub | Herramienta para administrar el proyecto y la versión de Unity. |
| Character Controller | Componente utilizado para controlar el desplazamiento del usuario. |
| Particle System | Componente utilizado para generar las burbujas de las peceras. |
| Canvas | Componente utilizado para desarrollar la interfaz del menú principal. |
| Colliders | Componentes utilizados para delimitar espacios y detectar colisiones. |
| Git | Sistema de control de versiones. |
| GitHub | Plataforma de almacenamiento y distribución del código fuente. |
| Windows | Sistema operativo de desarrollo y ejecución. |

## Integrante

Proyecto de desarrollo individual.

- **Nombre:** Hernández Monroy Melissa.
- **Institución:** Instituto Politécnico Nacional (IPN).
- **Escuela:** Escuela Superior de Cómputo (ESCOM).
- **Materia:** Graficación por Computadora.
- **Grupo:** 6CV3.
- **Año:** 2026.


## Requisitos del sistema

### Para abrir y modificar el proyecto

- Sistema operativo Windows de 64 bits.
- Unity Hub.
- Unity 6.3 LTS, versión 6000.3.28f1.
- Editor de código compatible con C#.
- Equipo compatible con los requisitos de Unity.
- Espacio de almacenamiento suficiente para los recursos del proyecto.

### Para ejecutar la aplicación compilada

- Sistema operativo Windows de 64 bits.
- Teclado y ratón.
- Equipo con capacidad para ejecutar aplicaciones gráficas tridimensionales.
- Carpeta completa de la aplicación compilada.

No es necesario instalar Unity para ejecutar la versión compilada del acuario.

## Instrucciones de instalación

Para descargar y abrir el código fuente del proyecto, se deben realizar los siguientes pasos:

1. Instalar Unity Hub desde la página oficial:

   https://unity.com/download

2. Instalar Unity 6.3 LTS, versión 6000.3.28f1.

3. Ingresar al repositorio del proyecto en GitHub.

4. Seleccionar el botón Code.

5. Seleccionar la opción Download ZIP o clonar el repositorio mediante GitHub Desktop.

6. Extraer los archivos descargados, en caso de utilizar el formato ZIP.

7. Abrir Unity Hub.

8. Seleccionar la opción Add y agregar el proyecto desde el almacenamiento local.

9. Seleccionar la carpeta que contiene los directorios Assets, Packages y ProjectSettings.

10. Abrir el proyecto y esperar a que Unity termine de importar los recursos necesarios.

## Instrucciones de ejecución

### Ejecución desde Unity

1. Abrir el proyecto desde Unity Hub.
2. Esperar a que finalice la carga de los recursos.
3. Localizar la escena correspondiente al menú principal dentro de Assets.
4. Abrir la escena.
5. Presionar el botón Play ubicado en la parte superior del editor.
6. Seleccionar el botón INICIAR.
7. Utilizar el teclado y el ratón para realizar el recorrido.
8. Presionar nuevamente Play para detener la ejecución dentro del editor.

## Descarga del ejecutable

El Acuario Virtual 3D está disponible para Windows de 64 bits. No es necesario instalar Unity para utilizar la aplicación.

[Descargar Acuario Virtual 3D v1.0.0](https://github.com/melihedezmonroy-ctrl/Acuariovirtual3d/releases/download/v1.0.0/AcuarioVirtual3D_v1.0.zip)

### Ejecución desde el archivo ejecutable

Una vez publicada la versión compilada en la sección Releases del repositorio:

1. Descargar el archivo AcuarioFinal.zip.
2. Extraer todos los archivos en una misma carpeta.
3. Abrir la carpeta AcuarioFinal.
4. Localizar el archivo Acuariovirtual3d.exe.
5. Hacer doble clic sobre el archivo ejecutable.
6. Esperar a que aparezca el menú principal.
7. Seleccionar el botón INICIAR para comenzar el recorrido.

**Importante:** no se debe separar el archivo ejecutable de los demás archivos y carpetas que lo acompañan, ya que son necesarios para el funcionamiento de la aplicación.

## Controles de navegación

| Tecla o dispositivo | Función |
|---|---|
| W | Avanzar. |
| S | Retroceder. |
| A | Desplazarse hacia la izquierda. |
| D | Desplazarse hacia la derecha. |
| Ratón | Cambiar la dirección de la cámara. |
| Esc | Liberar el cursor. |
| M | Regresar al menú principal. |

Para finalizar el recorrido, se debe presionar la tecla M y seleccionar el botón SALIR desde el menú principal.

## Estructura del repositorio

| Archivo o carpeta | Descripción |
|---|---|
| Assets | Contiene los scripts, escenas, modelos, materiales, imágenes y demás recursos del proyecto. |
| Packages | Contiene la configuración de los paquetes y dependencias de Unity. |
| ProjectSettings | Contiene las configuraciones generales del proyecto. |
| Evidencias | Contendrá las capturas de pantalla del funcionamiento del acuario. |
| README.md | Contiene la descripción e instrucciones del proyecto. |
| .gitignore | Define los archivos temporales que no deben incluirse en el repositorio. |
| .gitattributes | Contiene configuraciones relacionadas con el tratamiento de archivos mediante Git. |

## Organización del código

El código fuente del proyecto está desarrollado en C# y se organiza mediante componentes de Unity, separando las principales funcionalidades del sistema.

Los módulos principales son:

- Movimiento del jugador.
- Control de la cámara.
- Animación de especies acuáticas.
- Administración del menú principal.
- Navegación entre escenas.

La separación de funcionalidades facilita la comprensión, modificación y mantenimiento del código.

## Evidencias visuales del funcionamiento

### Menu principal

![Menu Principal](Evidencias/menu_principal.jpg)

### Sala 1. Peces tropicales

![Sala de peces tropicales](Evidencias/sala_1.jpg)

### Sala 2. Peces de agua dulce

![Sala de peces de agua dulce](Evidencias/sala_2.jpg)

### Sala 3. Medusas

![Sala de medusas](Evidencias/sala_3.jpg)

### Sala 4. Arrecifes de coral

![Sala de arrecifes de coral](Evidencias/sala_4.jpg)

### Carteles informativos

![Carteles informativos](Evidencias/carteles.jpg)
