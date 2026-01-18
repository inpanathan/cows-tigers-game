import { StrictMode, useEffect, useState } from "react";
import { createRoot } from "react-dom/client";
import { loadConfig, type HostConfig } from "./config";

type Status = "loading" | "ready" | "error";

function App() {
  const [status, setStatus] = useState<Status>("loading");
  const [config, setConfig] = useState<HostConfig | null>(null);

  useEffect(() => {
    loadConfig()
      .then((cfg) => {
        setConfig(cfg);
        setStatus("ready");
      })
      .catch(() => setStatus("error"));
  }, []);

  if (status === "loading") {
    return <div style={styles.center}>Loading configuration…</div>;
  }

  if (status === "error" || !config) {
    return <div style={styles.center}>Failed to load config.</div>;
  }

  return (
    <div style={styles.container}>
      <header style={styles.header}>
        <h1>Game WebGL Host</h1>
        <p>Env: {config.env}</p>
      </header>
      <section style={styles.section}>
        <p>Build path: {config.buildPath}</p>
        <p>Streaming assets: {config.streamingAssetsPath}</p>
        <p>CDN: {config.cdnBaseUrl || "local"}</p>
      </section>
      <section style={styles.section}>
        <p>Drop the Unity WebGL build into `public/Build` and `public/StreamingAssets`.</p>
        <p>Update `public/config/config.dev.json` for CDN paths/flags.</p>
      </section>
      {/* TODO: mount Unity loader script here once available */}
    </div>
  );
}

const styles: Record<string, React.CSSProperties> = {
  container: {
    fontFamily: "Inter, system-ui, -apple-system, sans-serif",
    margin: "0 auto",
    maxWidth: "720px",
    padding: "32px"
  },
  header: {
    display: "flex",
    justifyContent: "space-between",
    alignItems: "center",
    gap: "16px"
  },
  section: {
    marginTop: "16px",
    padding: "12px 0",
    borderTop: "1px solid #ddd"
  },
  center: {
    fontFamily: "Inter, system-ui, -apple-system, sans-serif",
    display: "flex",
    minHeight: "100vh",
    alignItems: "center",
    justifyContent: "center"
  }
};

const rootEl = document.getElementById("root");
if (!rootEl) {
  throw new Error("Missing #root element");
}

createRoot(rootEl).render(
  <StrictMode>
    <App />
  </StrictMode>
);

