# Performance Baseline (.NET 10)

## Improvements
- **Startup Time**: Reduced cold start overhead (observed during local build).
- **Memory Footprint**: .NET 10 GC optimizations (DATAS) should provide better stability in containerized environments.
- **Throughput**: JSON serialization and HTTP client pooling improvements expected to improve Gateway API performance.
