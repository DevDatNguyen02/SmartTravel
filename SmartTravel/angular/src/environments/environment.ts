import { Environment } from '@abp/ng.core';

const baseUrl = 'http://localhost:4200';

export const environment = {
  production: false,
  application: {
    baseUrl,
    name: 'SmartTravel',
    logoUrl: '',
  },
  oAuthConfig: {
    issuer: 'https://localhost:44318/',
    redirectUri: baseUrl,
    clientId: 'SmartTravel_App',
    responseType: 'code',
    scope: 'offline_access SmartTravel',
    requireHttps: true,
  },
  apis: {
    default: {
      url: 'https://localhost:44318',
      rootNamespace: 'SmartTravel',
    },
  },
} as Environment;
