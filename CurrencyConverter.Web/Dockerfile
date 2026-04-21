FROM node:20-alpine AS build
WORKDIR /src

COPY ["CurrencyConverter.Web/package.json", "CurrencyConverter.Web/package-lock.json", "CurrencyConverter.Web/"]
WORKDIR /src/CurrencyConverter.Web
RUN npm ci

COPY ["CurrencyConverter.Web/", "./"]
RUN npm run build -- --configuration development

FROM nginx:1.27-alpine AS runtime
COPY CurrencyConverter.Web/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /src/CurrencyConverter.Web/dist/CurrencyConverter.Web/browser /usr/share/nginx/html

EXPOSE 80

CMD ["nginx", "-g", "daemon off;"]
