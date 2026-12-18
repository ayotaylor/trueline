import createClient from 'openapi-fetch';

import type { paths } from '@/api/schema';

const baseUrl = process.env.EXPO_PUBLIC_API_URL;

if (!baseUrl) {
  throw new Error(
    'EXPO_PUBLIC_API_URL is not set. Copy ui/.env.example to ui/.env and restart Expo.',
  );
}

/** Typed client for the Trueline API, generated from contracts/openapi.json. */
export const apiClient = createClient<paths>({ baseUrl });
