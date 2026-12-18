// Runs before each test file's imports, so the API client is created with these.
process.env.EXPO_PUBLIC_API_URL = 'http://api.test';
globalThis.fetch = jest.fn();
