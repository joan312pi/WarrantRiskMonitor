
<script setup>
import { ref, watch } from 'vue'
import { getWarrantHistory } from '../api/warrantApi'

const props = defineProps({
  selectedWarrantId: {
    type: String,
    default: ''
  },
  refreshKey: {
    type: Number,
    default: 0
  }
})

const warrantId = ref('')
const historyList = ref([])
const loading = ref(false)
const errorMessage = ref('')
const searched = ref(false)

// 查詢歷史紀錄
const searchHistory = async () => {
  historyList.value = []
  errorMessage.value = ''
  searched.value = false

  if (!warrantId.value.trim()) {
    errorMessage.value = '請輸入權證代碼'
    return
  }

  loading.value = true

  try {
    const response = await getWarrantHistory(
      warrantId.value.trim()
    )

    console.log('API Response:', response)
    console.log('API Response Data:', response.data)

    historyList.value = response.data.data

    searched.value = true
  } catch (error) {
    console.error(error)

    errorMessage.value =
      error.response?.data?.message || '查詢歷史紀錄失敗'
  } finally {
    loading.value = false
  }
}

// 監聽父元件傳入的權證代碼
watch(
  [
    () => props.selectedWarrantId,
    () => props.refreshKey
  ],
  ([newWarrantId, newRefreshKey], [oldWarrantId, oldRefreshKey]) => {

    // 切換權證時，更新權證代碼
    if (newWarrantId && newWarrantId !== oldWarrantId) {
      warrantId.value = newWarrantId
    }

    // 有選取權證時才自動查詢
    if (newWarrantId) {
      searchHistory()
    }
  }
)

// 格式化日期
const formatDate = (dateString) => {
  if (!dateString) return ''

  return new Date(dateString).toLocaleString('zh-TW')
}
</script>

<template>
  <section class="history-section">
    <h2>試算歷史紀錄</h2>

    <div class="search-box">
      <input
        v-model="warrantId"
        type="text"
        placeholder="輸入權證代碼"
        @keyup.enter="searchHistory"
      />

      <button
        :disabled="loading"
        @click="searchHistory"
      >
        {{ loading ? '查詢中...' : '查詢紀錄' }}
      </button>
    </div>

    <p v-if="errorMessage" class="error">
      {{ errorMessage }}
    </p>

    <p v-if="loading" class="message">
      歷史紀錄載入中...
    </p>

    <div v-if="searched && !loading">
      <p class="info">
        {{ warrantId }} 共 {{ historyList.length }} 筆歷史紀錄
      </p>

      <div class="table-wrapper">
        <table class="history-table">
          <thead>
            <tr>
              <th>紀錄編號</th>
              <th>試算時間</th>
              <th>標的股價</th>
              <th>理論價格</th>
              <th>避險數量</th>
            </tr>
          </thead>

          <tbody>
            <tr
              v-for="item in historyList"
              :key="item.log_ID"
            >
              <td>{{ item.log_ID }}</td>
              <td>{{ formatDate(item.created_Time) }}</td>
              <td>{{ item.market_Price }}</td>
              <td>{{ item.theory_Price }}</td>
              <td>{{ item.hedge_Qty }}</td>
            </tr>

            <tr v-if="historyList.length === 0">
              <td colspan="5" class="empty">
                此權證尚無試算紀錄
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  </section>
</template>

<style scoped>
.history-section {
  background: white;
  padding: 24px;
  border-radius: 12px;
  margin-top: 24px;
}

.history-section h2 {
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

.search-box button {
  padding: 12px 20px;
  border: none;
  border-radius: 8px;
  background: #2563eb;
  color: white;
  cursor: pointer;
}

.search-box button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.info {
  color: #64748b;
  margin: 20px 0;
}

.message {
  padding: 20px;
  text-align: center;
}

.error {
  color: #dc2626;
  margin-top: 16px;
}

.table-wrapper {
  overflow-x: auto;
}

.history-table {
  width: 100%;
  border-collapse: collapse;
}

.history-table th,
.history-table td {
  padding: 12px;
  text-align: center;
  border-bottom: 1px solid #e5e7eb;
  white-space: nowrap;
}

.history-table th {
  background: #f8fafc;
  color: #334155;
}

.history-table tbody tr:hover {
  background: #f8fafc;
}

.empty {
  padding: 30px;
  color: #64748b;
}
</style>
