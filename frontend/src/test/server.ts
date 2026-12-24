import { setupServer } from 'msw/node';

/** Starts without handlers: every test states the answers it depends on. */
export const server = setupServer();
