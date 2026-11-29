
<script setup>
import DashboardView from './views/DashboardView.vue'
</script>

<template>
  <div class="app-container">
    <header class="header">
      <div>
        <h1>Warrant Risk Monitor</h1>
        <p>權證發行風險監控與避險試算系統</p>
      </div>
    </header>

    <DashboardView />
  </div>
</template>

<style>
* {
  box-sizing: border-box;
}

body {
  margin: 0;
  background: #f1f5f9;
  font-family: Arial, "Microsoft JhengHei", sans-serif;
  color: #1e293b;
}

.app-container {
  min-height: 100vh;
}

.header {
  background: #0f172a;
  color: white;
  padding: 24px 40px;
}

.header h1 {
  margin: 0;
  font-size: 24px;
}

.header p {
  margin: 8px 0 0;
  color: #cbd5e1;
}

@media (max-width: 768px) {
  .header {
    padding: 20px;
  }
}
</style>
