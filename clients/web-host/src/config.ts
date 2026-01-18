export type HostConfig = {
  env: string;
  cdnBaseUrl: string;
  buildPath: string;
  streamingAssetsPath: string;
  featureFlags?: Record<string, boolean>;
  endpoints?: Record<string, string>;
};

const DEFAULT_CONFIG: HostConfig = {
  env: "dev",
  cdnBaseUrl: "",
  buildPath: "/Build",
  streamingAssetsPath: "/StreamingAssets",
  featureFlags: {}
};

export async function loadConfig(path = "/config/config.dev.json"): Promise<HostConfig> {
  try {
    const res = await fetch(path, { cache: "no-store" });
    if (!res.ok) throw new Error(`HTTP ${res.status}`);
    const data = (await res.json()) as HostConfig;
    return { ...DEFAULT_CONFIG, ...data };
  } catch (err) {
    console.warn("Falling back to default host config", err);
    return DEFAULT_CONFIG;
  }
}

