import { useQuery } from '@tanstack/react-query';

import type { components } from '@/api/schema';
import { apiClient } from '@/lib/apiClient';

export type Health = components['schemas']['HealthResponse'];

/**
 * Asks the API for its health. A 503 still carries a health body (the API is up, the database
 * isn't), so it resolves rather than throws; only an unreachable API is an error.
 */
export function useHealth() {
  return useQuery({
    queryKey: ['health'],
    queryFn: async (): Promise<Health> => {
      const { data, error } = await apiClient.GET('/health');
      const health = data ?? error;
      if (!health) {
        throw new Error('The API returned no health information.');
      }
      return health;
    },
    retry: false,
  });
}
