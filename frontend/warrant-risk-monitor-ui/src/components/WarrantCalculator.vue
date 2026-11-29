
<script setup>
import { ref, watch } from 'vue'
import { calculateWarrant, saveTrial } from '../api/warrantApi'

const warrantId = ref('')
const marketPrice = ref(null)

const result = ref(null)
const loading = ref(false)
const saving = ref(false)
const errorMessage = ref('')
const successMessage = ref('')

const props = defineProps({
  selectedWarrantId: {
    type: String,
    default: ''
  }
})

const emit = defineEmits(['saved'])

// 監聽父元件傳入的權證代碼
watch(
  () => props.selectedWarrantId,
  (newValue) => {
    if (newValue) {
      warrantId.value = newValue

      // 清除上一筆試算結果
      result.value = null
      errorMessage.value = ''
      successMessage.value = ''
    }
  }
)

// 執行試算
const calculate = async () => {
  result.value = null
  errorMessage.value = ''
  successMessage.value = ''

  if (!warrantId.value.trim()) {
    errorMessage.value = '請輸入權證代碼'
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
      warrant_ID: warrantId.value.trim(),
      market_Price: Number(marketPrice.value)
    })

    result.value = response.data
  } catch (error) {
    console.error(error)
    errorMessage.value =
      error.response?.data?.message || '試算失敗，請確認權證代碼'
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
    console.error(error)
    errorMessage.value =
      error.response?.data?.message || '儲存試算紀錄失敗'
  } finally {
    saving.value = false
  }
}


</script>

<template>
  <section class="calculator">
    <h2>權證避險試算</h2>

    <div class="form-group">
      <label>權證代碼</label>

      <input
        v-model="warrantId"
        type="text"
        placeholder="例如 W00002C"
      />
    </div>

    <div class="form-group">
      <label>標的股價</label>

      <input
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
      :disabled="loading"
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

@media (max-width: 768px) {
  .result-grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}
</style>
