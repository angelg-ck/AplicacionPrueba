# Proyecto "AplicaciónPrueba"

 Esta aplicación consume una API que devuelve una respuesta Json

## FUNCIONES

## Botón "Consultar Json"
> Consume la API Json (https://jsonplaceholder.typicode.com/posts) y despliega los datos en el grid.


## Caja de filtrado "Filtar Datos"
> Al teclear un texto realiza un filtrado mostrando las concidencias encontradas en el grid
 
# Botón "Guardar datos en la BD"
> Este botón realiza la inserción de todos los refistros devueltos de la respuest Json devuelta a las base de datos.

# Botón "Limpiar BD"
> Este botón elimina todos los registos existentes en la bade de datos.

# NOTA: Para poder ejecutar el proyecto debe agregar la base de dtoas que se encuentra en el directorio "AplicacionPrueba\Database" de este proyecto a su servidor SQL Server. 
> El nombre del archivo es "PruebaDB.mdf". Igualmente debe modificar la cadena de conexión de la variable "connectionString" en el archivo "RespuestaJsonDataAccess" 
> que se encuentra en la carpeta "DataAccess" del proyecto; para que la cadena de conexión apunte a su servidor SQL Server.