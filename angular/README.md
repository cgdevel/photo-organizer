# FotoSort 📸

Aplicación Angular que organiza tus fotos por reconocimiento facial, sin servidores.

## Qué hace

1. Selecciona fotos (arrastra carpeta o elige archivos)
2. Redimensiona a 2048px manteniendo proporción
3. Detecta rostros con face-api.js (100% en el navegador)
4. Agrupa fotos por persona
5. Descarga como ZIP (por grupo o todo junto)

## Instalación

```bash
npm install
ng serve
# Abre http://localhost:4200
```

## Ajustar precisión

En `src/app/services/face.service.ts`, línea `groupByFaces(donephotos, 0.5)`:
- 0.35–0.45 → más estricto, más grupos
- 0.50 → recomendado
- 0.55–0.65 → más permisivo, menos grupos

## Stack

- Angular 19 + face-api.js + JSZip + Canvas API
- 100% en el navegador, tus fotos nunca salen de tu dispositivo
