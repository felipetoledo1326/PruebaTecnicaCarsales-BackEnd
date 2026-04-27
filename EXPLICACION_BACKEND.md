# Resumen del Proyecto: Backend (El Motor de Datos)

## ¿Qué construimos?
Creamos una "Pasarela" o intermediario usando **.NET 8**. En el mundo del software, a esto se le llama **BFF (Backend for Frontend)**. En lugar de que la página web se conecte directamente a la API pública de Rick & Morty, la página web se conecta a nuestro propio servidor, y este servidor es quien va a buscar los datos.

## ¿Por qué lo hicimos así? (Beneficios de Negocio)
1. **Mayor Seguridad:** Si el día de mañana la API de Rick & Morty requiere contraseñas o tokens de pago, estos quedan guardados en nuestro servidor y nunca viajan al navegador del usuario, donde cualquiera podría robarlos.
2. **Ahorro de Datos y Velocidad:** La API de Rick & Morty nos envía mucha información (fechas, URLs de imágenes, personajes que aparecen, etc.). Nuestro servidor filtra solo lo que la pantalla necesita mostrar y descarta el resto. Esto hace que la web cargue más rápido en los celulares de los usuarios.

## Funcionalidades Clave (Explicación Sencilla)

### 1. Manejador Global de Errores (Safety Net)
- **Qué es:** Es una "red de seguridad" que atrapa cualquier problema inesperado en el servidor.
- **Por qué:** Si la API de Rick & Morty se cae o falla, nuestro sistema no "explota". En su lugar, atrapa el error de forma elegante y le envía a la pantalla web un mensaje amigable y estandarizado ("Tuvimos un problema, intenta más tarde"), mejorando la experiencia del usuario.

### 2. Gestor Inteligente de Conexiones (IHttpClientFactory)
- **Qué es:** Un administrador que se encarga de abrir y cerrar las "llamadas telefónicas" hacia el servidor de Rick & Morty.
- **Por qué:** Si mil usuarios entran a nuestra web al mismo tiempo y hacen peticiones mal manejadas, nuestro servidor se quedaría sin "líneas telefónicas" (agotamiento de puertos) y colapsaría. Este gestor recicla las líneas para que el sistema sea estable y no se caiga bajo presión.

### 3. Paginación Delegada
- **Qué es:** Pedimos los datos "por partes" (Página 1, Página 2) en lugar de pedir todos los episodios de la serie de un solo golpe.
- **Por qué:** Evita pantallas de carga infinitas y reduce drásticamente el consumo de memoria tanto en nuestro servidor como en el dispositivo del usuario.
