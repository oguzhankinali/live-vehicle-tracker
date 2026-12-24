import { http, HttpResponse } from 'msw';
import { setupServer } from 'msw/node';

/** Only line names have a default answer. Every test states the other answers it depends on. */
export const server = setupServer(http.get('*/api/lines', () => HttpResponse.json([])));
