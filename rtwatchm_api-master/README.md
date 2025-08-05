# README
## RTWatchM API
### 主要功能

配合 RTWatch M 專案進行設備維護及生理資訊上傳作業

1. 提供會員資料處理

2. 提供 生理資料上傳作業

3. 提供設備設定檔維護作業

4. 提供 API 生存確認機制

### API 說明文件
- http://release_ip/swagger/index.html

### 授權

此專案採用的 License為 [Apache-2.0](https://www.apache.org/licenses/LICENSE-2.0)

### Image 使用方式

-  docker-compose 執行方式

  ```yaml
  version: "3.7"
  
  services:
    rtwatch_m_api:
      image: rtwatch_m_api:latest
      restart: always
      # 指定對外Port
      ports:
        - "80:80"
      # 指定靜態資料夾的對應位置
      volumes:
        - ./content:/app/content
      # 配合實際需求的db位置進行修正, 若 ASPNETCORE_ENVIRONMENT 為 Production 會停用 Swagger
      environment:
        - ASPNETCORE_ENVIRONMENT=Staging
        - DATABASE_HOST=db
        - DATABASE_PORT=3306
        - DATABASE_USER=root
        - DATABASE_PASSWORD=PWD
  ```

- 查看日誌

  ```  bash
  $ docker logs some-rtwatch_m_api
  ```

- 查看 bash shell

  ```bash
  $ docker exec -it some_rtwatch_m_api bash
  ```



