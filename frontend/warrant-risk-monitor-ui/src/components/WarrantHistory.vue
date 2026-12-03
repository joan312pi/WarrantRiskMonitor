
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

// 請求編號，避免舊 API 回應覆蓋新資料
let requestSequence = 0

// 整理 API 錯誤訊息
const getApiErrorMessage = (error) => {
  const data = error.response?.data
  const message = data?.message || data?.Message

  if (message) {
    return message
  }

  if (data?.errors && typeof data.errors === 'object') {
    const errors = Object.values(data.errors).flat()

    if (errors.length > 0) {
      return errors.join('、')
    }
  }

  switch (error.response?.status) {
    case 400:
      return '輸入資料不正確'
    case 404:
      return '查無此權證資料'
    case 500:
      return '伺服器發生錯誤，請稍後再試'
    default:
      return '查詢歷史紀錄失敗，請稍後再試'
  }
}

// 查詢歷史紀錄
const searchHistory = async () => {
  // 建立新的請求編號，使舊請求失效
  const currentRequest = ++requestSequence

  // 先清除舊資料
  historyList.value = []
  errorMessage.value = ''
  searched.value = false
  loading.value = false

  const inputWarrantId = warrantId.value.trim()

  if (!inputWarrantId) {
    errorMessage.value = '請輸入權證代碼'
    return
  }

  if (inputWarrantId.length > 10) {
    errorMessage.value = '權證代碼不可超過 10 個字元'
    return
  }

  loading.value = true

  try {
    const response = await getWarrantHistory(inputWarrantId)

    // 只允許最新的請求更新資料
    if (currentRequest !== requestSequence) return

    historyList.value = response.data.data || []
    searched.value = true
  } catch (error) {
    // 忽略已經失效的舊請求
    if (currentRequest !== requestSequence) return

    console.error('歷史紀錄 API 錯誤：', error)

    historyList.value = []
    searched.value = false
    errorMessage.value = getApiErrorMessage(error)
  } finally {
    // 只允許最新的請求修改 loading 狀態
    if (currentRequest === requestSequence) {
      loading.value = false
    }
  }
}

// 清空歷史紀錄
const clearHistory = () => {
  // 讓尚未完成的 API 請求失效
  requestSequence++

  warrantId.value = ''
  historyList.value = []
  errorMessage.value = ''
  searched.value = false
  loading.value = false
}

// 監聽父元件傳入的權證代碼及更新通知
watch(
  [
    () => props.selectedWarrantId,
    () => props.refreshKey
  ],
  ([newWarrantId]) => {
    if (newWarrantId) {
      warrantId.value = newWarrantId
      searchHistory()
    } else {
      clearHistory()
    }
  }
)

// 格式化日期
const formatDate = (dateString) => {
  if (!dateString) return '-'

  const date = new Date(dateString)

  if (Number.isNaN(date.getTime())) return '-'

  return date.toLocaleString('zh-TW')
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
        :disabled="loading"
        @keyup.enter="searchHistory"
      />

      <button
        :disabled="loading"
        @click="searchHistory"
        aria-label="查詢紀錄"
      >
        <i v-if="loading" class="fa-solid fa-spinner fa-spin"></i>
        <i v-else class="fa-solid fa-magnifying-glass"></i>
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
        {{ warrantId }} 最新紀錄 {{ historyList.length }} 筆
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
  padding: 12px 12px;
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
