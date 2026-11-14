# Nông trại Chise (prototype)

Game nông trại nhỏ làm bằng Unity 2022.3.62f2, chạy trên web (WebGL).

## Chơi
Chọn hạt ở thanh dưới → bấm ô trống để gieo → bấm lại để tưới (cây chỉ lớn khi đất ẩm) → cây chín thì bấm để thu hoạch.

## Build lại bản web
Mở project bằng Unity 2022.3.62f2 (cần module WebGL) → menu **Farm → Build WebGL**.
Hoặc dòng lệnh:

    Unity.exe -batchmode -nographics -projectPath . -executeMethod WebGLBuilder.Build -logFile build.log

Kết quả nằm ở `Build/WebGL` (đã commit sẵn).

## Deploy Vercel
`vercel.json` trỏ `outputDirectory` vào `Build/WebGL`, không có bước build.
Import repo trên Vercel, giữ mặc định, bấm Deploy. Sau mỗi lần build lại bản web, commit `Build/WebGL` rồi push.
