import axios from 'axios'

// 建立 API 共用設定
const api = axios.create({
  baseURL: '/api',
  timeout: 10000
})

// 查詢權證清單
export const getWarrantList = (keyword = '', page = 1, pageSize = 20) => {
  return api.get('/Warrant', {
    params: {
      keyword,
      page,
      pageSize
    }
  })
}

// 權證試算
export const calculateWarrant = (data) => {
  return api.post('/Warrant/calculate', data)
}

// 儲存試算紀錄
export const saveTrial = (data) => {
  return api.post('/Warrant/save-trial', data)
}

// 查詢最近 10 筆試算紀錄
export const getWarrantHistory = (warrantId) => {
  return api.get(`/Warrant/${warrantId}/history`)
}