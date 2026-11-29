
<script setup>
defineProps({
  warrants: {
    type: Array,
    default: () => [],
  },
})

const emit = defineEmits(['select-warrant'])

const selectWarrant = (warrant) => {
  emit('select-warrant', warrant)
}
</script>

<template>
  <div class="table-wrapper">
    <table class="warrant-table">
      <thead>
        <tr>
          <th>權證代碼</th>
          <th>履約價</th>
          <th>轉換比例</th>
          <th>權證類型</th>
          <th>持倉數量</th>
        </tr>
      </thead>

      <tbody>
        <tr
          v-for="warrant in warrants"
          :key="warrant.warrant_ID"
          @click="selectWarrant(warrant)"
          class="clickable-row"
        >
          <td>{{ warrant.warrant_ID }}</td>
          <td>{{ warrant.strike_Price }}</td>
          <td>{{ warrant.conversion_Ratio }}</td>
          <td>
            <span
              class="type-badge"
              :class="warrant.warrant_Type.toLowerCase()"
            >
              {{ warrant.warrant_Type }}
            </span>
          </td>
          <td>{{ warrant.position_Qty.toLocaleString() }}</td>
        </tr>

        <tr v-if="warrants.length === 0">
          <td colspan="5" class="empty">
            沒有符合條件的權證資料
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<style scoped>
.table-wrapper {
  width: 100%;
  overflow-x: auto;
}

.warrant-table {
  width: 100%;
  border-collapse: collapse;
  background: white;
}

.warrant-table th,
.warrant-table td {
  padding: 14px;
  border-bottom: 1px solid #e5e7eb;
  text-align: center;
  white-space: nowrap;
}

.warrant-table th {
  background: #f8fafc;
  color: #334155;
}

.warrant-table tbody tr:hover {
  background: #f8fafc;
}

.type-badge {
  padding: 4px 10px;
  border-radius: 20px;
  font-size: 12px;
  font-weight: bold;
}

.call {
  background: #dcfce7;
  color: #166534;
}

.put {
  background: #dbeafe;
  color: #1e40af;
}

.empty {
  padding: 30px;
  color: #6b7280;
}

.clickable-row {
  cursor: pointer;
}

.clickable-row:hover {
  background: #eff6ff;
}
</style>
