
<script setup>
import { ref, onMounted } from 'vue'
import { getWarrantList } from '../api/warrantApi'
import WarrantTable from '../components/WarrantTable.vue'
import WarrantCalculator from '../components/WarrantCalculator.vue'
import WarrantHistory from '../components/WarrantHistory.vue'

const warrants = ref([])
const keyword = ref('')
const currentPage = ref(1)
const pageSize = ref(20)
const totalCount = ref(0)
const totalPages = ref(0)

const loading = ref(false)
const errorMessage = ref('')

const historyRefreshKey = ref(0)

const resetKey = ref(0)

const refreshHistory = () => {
  historyRefreshKey.value++
}

const clearSelection = () => {
  selectedWarrant.value = null
  resetKey.value++
  historyRefreshKey.value++
}

const selectedWarrant = ref(null)

// 取得權證清單
const fetchWarrants = async () => {
  // API 尚未完成時，不重複送出請求
  if (loading.value) return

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

    // 搜尋結果為 0 筆時，清空所有相關資料
    if (warrants.value.length === 0) {
      clearSelection()
    }
  } catch (error) {
    console.error('取得權證資料失敗：', error)

    // 清空舊的權證資料
    warrants.value = []
    totalCount.value = 0
    totalPages.value = 0
    currentPage.value = 1

    // 清除目前選取的權證及相關資料
    clearSelection()

    errorMessage.value = '取得權證資料失敗'
  } finally {
    loading.value = false
  }
}

// 搜尋
const searchWarrants = () => {
  clearSelection()
  currentPage.value = 1
  fetchWarrants()
}

const handleSelectWarrant = (warrant) => {
  selectedWarrant.value = warrant
}

const handleWarrantNotFound = () => {
  // 清除目前選取的權證
  selectedWarrant.value = null

  // 強制觸發歷史紀錄元件的 watch
  historyRefreshKey.value++
}

// 換頁
const changePage = (page) => {
  if (page < 1 || page > totalPages.value) return

  clearSelection()
  currentPage.value = page
  fetchWarrants()
}

// 初次載入
onMounted(() => {
  fetchWarrants()
})
</script>

<template>
  <main class="dashboard">
    <!-- 權證清單 -->
    <section class="search-section">
      <h2>權證清單</h2>

      <div class="search-box">
        <input
          v-model="keyword"
          type="text"
          placeholder="輸入權證代碼"
          :disabled="loading"
          @keyup.enter="searchWarrants"
          maxlength="10"
        />

        <button :disabled="loading" @click="searchWarrants" aria-label="搜尋">
          <i v-if="loading" class="fa-solid fa-spinner fa-spin"></i>
          <i v-else class="fa-solid fa-magnifying-glass"></i>
        </button>
      </div>

      <div class="info">
        共 {{ totalCount.toLocaleString() }} 筆資料
      </div>
    </section>

    <!-- 載入與錯誤訊息 -->
    <div v-if="loading" class="message">
      資料載入中...
    </div>

    <div v-if="errorMessage" class="message error">
      {{ errorMessage }}
    </div>

    <!-- 權證資料表 -->
    <WarrantTable
      v-if="!loading"
      :warrants="warrants"
      @select-warrant="handleSelectWarrant"
    />

    <!-- 分頁：有資料才顯示 -->
    <section v-if="totalPages > 0" class="pagination">
      <button
        :disabled="currentPage <= 1"
        @click="changePage(currentPage - 1)"
      >
        <i class="fa-solid fa-angle-left"></i>
      </button>

      <span>
        第 {{ currentPage }} / {{ totalPages }} 頁
      </span>

      <button
        :disabled="currentPage >= totalPages"
        @click="changePage(currentPage + 1)"
      >
       <i class="fa-solid fa-angle-right"></i>
      </button>
    </section>


    <!-- 權證試算 -->
    <WarrantCalculator
        :selected-warrant-id="selectedWarrant?.warrant_ID || ''"
        :selected-warrant="selectedWarrant"
        :reset-key="resetKey"
        @saved="refreshHistory"
        @warrant-not-found="handleWarrantNotFound"
    />

    <!-- 歷史試算紀錄 -->
    <WarrantHistory
        :selected-warrant-id="selectedWarrant?.warrant_ID || ''" :refresh-key="historyRefreshKey"
    />

    
  </main>
</template>

<style>
.dashboard {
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
  padding: 10px 12px;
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
  .dashboard {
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
