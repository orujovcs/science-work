FROM node
WORKDIR /app
COPY package.json .
RUN npm i
COPY . .
## EXPOSE [Port you mentioned in the vite.config file]
# RUN npm install
RUN npm run build
EXPOSE 3000
CMD ["npm", "run", "prod"]
