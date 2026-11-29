<script setup>
import { ref, onMounted } from 'vue'
import { getWarrantList } from './api/warrantApi'
import WarrantTable from './components/WarrantTable.vue'
import WarrantCalculator from './components/WarrantCalculator.vue'
import WarrantHistory from './components/WarrantHistory.vue'

const warrants = ref([])
const keyword = ref('')
const currentPage = ref(1)
const pageSize = ref(20)
const totalCount = ref(0)
const totalPages = ref(0)

const loading = ref(false)
const errorMessage = ref('')

// 取得權證清單
const fetchWarrants = async () => {
  loading.value = true
  errorMessage.value = ''

  try {
    const response = await getWarrantList(
      keyword.value,
      currentPage.value,
      pageSize.value
    )

    const result = response.data

    warrants.value = result.data
    totalCount.value = result.totalCount
    totalPages.value = result.totalPages
  } catch (error) {
    console.error(error)
    errorMessage.value = '取得權證資料失敗'
  } finally {
    loading.value = false
  }
}

// 搜尋
const searchWarrants = () => {
  currentPage.value = 1
  fetchWarrants()
}

// 換頁
const changePage = (page) => {
  if (page < 1 || page > totalPages.value) return

  currentPage.value = page
  fetchWarrants()
}

// 初次載入
onMounted(() => {
  fetchWarrants()
})
</script>

<template>
  <div class="app-container">

    <header class="header">
      <div>
        <h1>Warrant Risk Monitor</h1>
        <p>權證發行風險監控與避險試算系統</p>
      </div>
    </header>

    <main>
      <section class="search-section">
        <h2>權證清單</h2>

        <div class="search-box">
          <input
            v-model="keyword"
            type="text"
            placeholder="輸入權證代碼"
            @keyup.enter="searchWarrants"
          />

          <button @click="searchWarrants">
            搜尋
          </button>
        </div>

        <div class="info">
          共 {{ totalCount.toLocaleString() }} 筆資料
        </div>
      </section>

      <div v-if="loading" class="message">
        資料載入中...
      </div>

      <div v-if="errorMessage" class="message error">
        {{ errorMessage }}
      </div>

      <WarrantTable
        v-if="!loading"
        :warrants="warrants"
      />

      <WarrantCalculator />
      <WarrantHistory />

      <section class="pagination">
        <button
          :disabled="currentPage <= 1"
          @click="changePage(currentPage - 1)"
        >
          上一頁
        </button>

        <span>
          第 {{ currentPage }} / {{ totalPages }} 頁
        </span>

        <button
          :disabled="currentPage >= totalPages"
          @click="changePage(currentPage + 1)"
        >
          下一頁
        </button>
      </section>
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

.header h1 {
  margin: 0;
  font-size: 24px;
}

.header p {
  margin: 8px 0 0;
  color: #cbd5e1;
}

main {
  max-width: 1200px;
  margin: 40px auto;
  padding: 0 24px;
}

.search-section {
  background: white;
  padding: 24px;
  border-radius: 12px;
  margin-bottom: 24px;
}

.search-section h2 {
  margin-top: 0;
}

.search-box {
  display: flex;
  gap: 12px;
}

.search-box input {
  flex: 1;
  padding: 12px;
  border: 1px solid #cbd5e1;
  border-radius: 8px;
  font-size: 16px;
}

.search-box button,
.pagination button {
  padding: 10px 20px;
  border: none;
  border-radius: 8px;
  background: #2563eb;
  color: white;
  cursor: pointer;
}

.search-box button:hover,
.pagination button:not(:disabled):hover {
  background: #1d4ed8;
}

.search-box button:disabled,
.pagination button:disabled {
  background: #cbd5e1;
  cursor: not-allowed;
}

.info {
  margin-top: 16px;
  color: #64748b;
}

.message {
  padding: 20px;
  text-align: center;
}

.error {
  color: #dc2626;
}

.pagination {
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 20px;
  padding: 24px;
}

@media (max-width: 768px) {
  .header {
    padding: 20px;
  }

  main {
    margin: 20px auto;
    padding: 0 12px;
  }

  .search-section {
    padding: 16px;
  }

  .pagination {
    gap: 10px;
  }
}
</style>