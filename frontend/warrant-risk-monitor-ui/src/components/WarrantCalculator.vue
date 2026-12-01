
<script setup>
import { ref, watch } from 'vue'
import { calculateWarrant, saveTrial } from '../api/warrantApi'

const warrantId = ref('')
const marketPrice = ref(null)
const selectedWarrant = ref(null)

const result = ref(null)
const loading = ref(false)
const saving = ref(false)
const errorMessage = ref('')
const successMessage = ref('')

const props = defineProps({
  selectedWarrantId: {
    type: String,
    default: ''
  },
  selectedWarrant: {
    type: Object,
    default: null
  },
  resetKey: {
    type: Number,
    default: 0
  }
})

const emit = defineEmits(['saved', 'warrant-not-found'])

// 整理 API 回傳的錯誤訊息
const getApiErrorMessage = (error) => {
  const data = error.response?.data

  // 1. 取得後端直接回傳的 Message / message
  const message = data?.message || data?.Message

  if (message) {
    return message
  }

  // 2. 取得 ASP.NET Core DTO 驗證錯誤
  if (data?.errors && typeof data.errors === 'object') {
    const errors = Object.values(data.errors).flat()

    if (errors.length > 0) {
      return errors.join('、')
    }
  }

  // 3. 依 HTTP 狀態碼提供預設訊息
  switch (error.response?.status) {
    case 400:
      return '輸入資料不正確，請重新確認'
    case 404:
      return '查無此權證資料'
    case 500:
      return '伺服器發生錯誤，請稍後再試'
    default:
      return '試算失敗，請稍後再試'
  }
}

// 監聽父元件傳入的權證代碼
watch(
  () => props.selectedWarrantId,
  (newValue) => {
    if (newValue) {
      warrantId.value = newValue

      // 保存目前選取的權證完整資料
      selectedWarrant.value = props.selectedWarrant

      // 清除上一筆試算結果
      result.value = null
      errorMessage.value = ''
      successMessage.value = ''
    } else {
      selectedWarrant.value = null
    }
  }
)

// 監聽父元件的重設通知
watch(
  () => props.resetKey,
  () => {
    selectedWarrant.value = null
    warrantId.value = ''
    marketPrice.value = null
    result.value = null
    errorMessage.value = ''
    successMessage.value = ''
  }
)

// 執行試算
const calculate = async () => {
  result.value = null
  errorMessage.value = ''
  successMessage.value = ''

  const inputWarrantId = warrantId.value.trim()

  if (!inputWarrantId) {
    errorMessage.value = '請輸入權證代碼'
    return
  }

  if (inputWarrantId.length > 10) {
    errorMessage.value = '權證代碼不可超過 10 個字元'
    return
  }

  if (
    marketPrice.value === null ||
    marketPrice.value === '' ||
    !Number.isFinite(Number(marketPrice.value)) ||
    Number(marketPrice.value) <= 0
  ) {
    errorMessage.value = '請輸入有效的標的股價'
    return
  }

  loading.value = true

  try {
    const response = await calculateWarrant({
      warrant_ID: inputWarrantId,
      market_Price: Number(marketPrice.value)
    })

    result.value = response.data
    } catch (error) {
    console.error('試算 API 錯誤：', error)

    // 清空舊的試算結果
    result.value = null

    if (error.response?.status === 404) {
      // 通知 DashboardView：查無權證
      emit('warrant-not-found')
    }

    // 統一處理所有 API 錯誤訊息
    errorMessage.value = getApiErrorMessage(error)
  } finally {
    loading.value = false
  }
}

// 儲存試算紀錄
const save = async () => {
  if (!result.value) return

  saving.value = true
  errorMessage.value = ''
  successMessage.value = ''

  try {
    await saveTrial({
      warrant_ID: result.value.warrant_ID,
      market_Price: result.value.market_Price
    })

    successMessage.value = '試算紀錄儲存成功'

    // 通知父元件：試算紀錄已儲存
    emit('saved')
  } catch (error) {
    console.error('儲存試算紀錄錯誤：', error)
    errorMessage.value = getApiErrorMessage(error)
  } finally {
    saving.value = false
  }
}

</script>

<template>
  <section class="calculator">
    <h2>權證避險試算</h2>

    <!-- 目前選取的權證資訊 -->
    <div v-if="selectedWarrant" class="selected-warrant">
      <h3>目前選取的權證</h3>

      <div class="warrant-info-grid">
        <div class="warrant-info-item">
          <span>權證代碼</span>
          <strong>{{ selectedWarrant.warrant_ID }}</strong>
        </div>

        <div class="warrant-info-item">
          <span>權證類型</span>
          <strong>{{ selectedWarrant.warrant_Type }}</strong>
        </div>

        <div class="warrant-info-item">
          <span>履約價</span>
          <strong>{{ selectedWarrant.strike_Price }}</strong>
        </div>

        <div class="warrant-info-item">
          <span>轉換比例</span>
          <strong>{{ selectedWarrant.conversion_Ratio }}</strong>
        </div>

        <div class="warrant-info-item">
          <span>持倉數量</span>
          <strong>
            {{ selectedWarrant.position_Qty.toLocaleString() }}
          </strong>
        </div>
      </div>
    </div>

    <div class="form-group">
      <label for="calWarrantId">權證代碼</label>

      <input
        id="calWarrantId"
        v-model="warrantId"
        type="text"
        placeholder="請輸入權證代碼(ex：W00002C)"
      />
    </div>

    <div class="form-group">
      <label for="marketPrice">標的股價</label>

      <input
        id="marketPrice"
        v-model.number="marketPrice"
        type="number"
        min="0.01"
        step="0.01"
        placeholder="請輸入標的股價"
        @keyup.enter="calculate"
      />
    </div>

    <button
      class="calculate-btn"
      :disabled="loading || saving"
      @click="calculate"
    >
      {{ loading ? '計算中...' : '開始試算' }}
    </button>

    <p v-if="errorMessage" class="error">
      {{ errorMessage }}
    </p>

    <div v-if="result" class="result-section">
      <h3>試算結果</h3>

      <div class="result-grid">
        <div class="result-card">
          <span>權證代碼</span>
          <strong>{{ result.warrant_ID }}</strong>
        </div>

        <div class="result-card">
          <span>權證類型</span>
          <strong>{{ result.warrant_Type }}</strong>
        </div>

        <div class="result-card">
          <span>履約價</span>
          <strong>{{ result.strike_Price }}</strong>
        </div>

        <div class="result-card">
          <span>標的股價</span>
          <strong>{{ result.market_Price }}</strong>
        </div>

        <div class="result-card">
          <span>轉換比例</span>
          <strong>{{ result.conversion_Ratio }}</strong>
        </div>

        <div class="result-card">
          <span>持倉數量</span>
          <strong>
            {{ result.position_Qty.toLocaleString() }}
          </strong>
        </div>

        <div class="result-card highlight">
          <span>理論價格</span>
          <strong>{{ result.theory_Price }}</strong>
        </div>

        <div class="result-card highlight">
          <span>Delta</span>
          <strong>{{ result.delta }}</strong>
        </div>

        <div class="result-card highlight">
          <span>避險數量</span>
          <strong>{{ result.hedge_Qty }}</strong>
        </div>
      </div>

      <button
        class="save-btn"
        :disabled="saving"
        @click="save"
      >
        {{ saving ? '儲存中...' : '儲存試算紀錄' }}
      </button>

      <p v-if="successMessage" class="success">
        {{ successMessage }}
      </p>
    </div>
  </section>
</template>

<style scoped>
.calculator {
  background: white;
  padding: 24px;
  border-radius: 12px;
  margin-top: 24px;
}

.calculator h2 {
  margin-top: 0;
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: 8px;
  margin-bottom: 20px;
}

.form-group label {
  font-weight: 600;
}

.form-group input {
  padding: 12px;
  border: 1px solid #cbd5e1;
  border-radius: 8px;
  font-size: 16px;
}

.calculate-btn,
.save-btn {
  padding: 12px 20px;
  border: none;
  border-radius: 8px;
  color: white;
  cursor: pointer;
}

.calculate-btn {
  background: #2563eb;
}

.save-btn {
  background: #16a34a;
  margin-top: 20px;
}

button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.result-section {
  margin-top: 24px;
  padding-top: 20px;
  border-top: 1px solid #e5e7eb;
}

.result-grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 12px;
}

.result-card {
  display: flex;
  flex-direction: column;
  gap: 10px;
  padding: 16px;
  background: #f8fafc;
  border-radius: 10px;
  overflow-wrap: anywhere;
}

.result-card span {
  color: #64748b;
  font-size: 14px;
}

.result-card strong {
  font-size: 20px;
}

.highlight {
  background: #eff6ff;
}

.error {
  color: #dc2626;
  margin-top: 16px;
}

.success {
  color: #16a34a;
  margin-top: 16px;
}

.selected-warrant {
  margin-bottom: 24px;
  padding: 20px;
  background: #f8fafc;
  border: 1px solid #e2e8f0;
  border-radius: 10px;
}

.selected-warrant h3 {
  margin-top: 0;
  margin-bottom: 16px;
  color: #334155;
}

.warrant-info-grid {
  display: grid;
  grid-template-columns: repeat(5, minmax(0, 1fr));
  gap: 12px;
}

.warrant-info-item {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.warrant-info-item span {
  color: #64748b;
  font-size: 13px;
}

.warrant-info-item strong {
  color: #1e293b;
  font-size: 17px;
}

@media (max-width: 768px) {
  .warrant-info-grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}

@media (max-width: 768px) {
  .result-grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}
</style>
