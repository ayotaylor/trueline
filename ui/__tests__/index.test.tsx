import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen } from '@testing-library/react-native';

import Home from '@/app/index';

const fetchMock = jest.mocked(fetch);

function jsonResponse(status: number, body: unknown) {
  return new Response(JSON.stringify(body), {
    status,
    headers: { 'Content-Type': 'application/json' },
  });
}

const queryClients: QueryClient[] = [];

async function renderHome() {
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false } } });
  queryClients.push(queryClient);
  await render(
    <QueryClientProvider client={queryClient}>
      <Home />
    </QueryClientProvider>,
  );
}

describe('Home screen', () => {
  beforeEach(() => fetchMock.mockReset());

  // Clearing stops each client's cache timers, so Jest can exit when the run ends.
  afterEach(() => queryClients.splice(0).forEach((client) => client.clear()));

  it('shows the app name as a header', async () => {
    fetchMock.mockResolvedValue(jsonResponse(200, { status: 'ok', database: 'ok' }));

    await renderHome();

    expect(screen.getByRole('header', { name: 'Trueline' })).toBeOnTheScreen();
    await screen.findByText('API: ok / Database: ok');
  });

  it('shows API and database ok when the API is healthy', async () => {
    fetchMock.mockResolvedValue(jsonResponse(200, { status: 'ok', database: 'ok' }));

    await renderHome();

    expect(await screen.findByText('API: ok / Database: ok')).toBeOnTheScreen();
    const [request] = fetchMock.mock.calls[0] as [Request];
    expect(request.url).toBe('http://api.test/health');
  });

  it('shows the database as unavailable when the API returns 503', async () => {
    fetchMock.mockResolvedValue(
      jsonResponse(503, { status: 'degraded', database: 'unavailable' }),
    );

    await renderHome();

    expect(await screen.findByText('API: ok / Database: unavailable')).toBeOnTheScreen();
  });

  it('shows the API as unreachable when the request fails', async () => {
    fetchMock.mockRejectedValue(new TypeError('Network request failed'));

    await renderHome();

    expect(await screen.findByText('API: unreachable')).toBeOnTheScreen();
    expect(screen.getByText('Network request failed')).toBeOnTheScreen();
  });
});
