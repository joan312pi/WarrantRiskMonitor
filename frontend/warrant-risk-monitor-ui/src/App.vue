
<script setup>
import DashboardView from './views/DashboardView.vue'
</script>

<template>
  <div class="app-container">
    <header class="header">
      <div class="header-content">
        <p>Warrant Risk Monitor</p>
        <h1>權證發行風險監控與避險試算系統</h1>
      </div>
    </header>

    <main class="main-content">
      <DashboardView />
    </main>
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

.header-content {
  max-width: 1440px;
  margin: 0 auto;
}

.header p {
  margin: 0;
  font-size: 0.8em;
  color:#999;
}

.header h1 {
  margin: 8px 0 0;
  color: #fff;
  font-size: 1.5em;
}

.main-content {
  width: 100%;
}

@media (max-width: 768px) {
  .header {
    padding: 20px;
  }
}
</style>
