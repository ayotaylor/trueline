import { StyleSheet, Text, View } from 'react-native';

import { useHealth } from '@/features/health/useHealth';

export default function Home() {
  const health = useHealth();

  return (
    <View style={styles.container}>
      <Text accessibilityRole="header" style={styles.title}>
        Trueline
      </Text>
      {health.isPending ? (
        <Text>Checking API…</Text>
      ) : health.isError ? (
        <>
          <Text>API: unreachable</Text>
          <Text>{health.error.message}</Text>
        </>
      ) : (
        <Text>
          API: ok / Database: {health.data.database}
        </Text>
      )}
    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, alignItems: 'center', justifyContent: 'center', gap: 8, padding: 16 },
  title: { fontSize: 24, fontWeight: '600' },
});
