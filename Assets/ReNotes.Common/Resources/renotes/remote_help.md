# NotesSL 演奏 · 远程控制说明（给 AI 助手）

你正在通过 HTTP 控制用户电脑上一台正在运行的「NotesSL」（《BanG Dream! Our Notes》里的单人演奏，版本 {{VERSION}}）。
你可以：查歌曲、开始演奏或让游戏自动演奏、读写演奏设置和卡组、看成绩和统计、生成成绩图、截图。
这些接口只能操作这个程序，不能执行命令，也不能读写它自己以外的文件。

## 1. 怎么调用

- 地址：`{{BASE}}`
- 令牌：`{{TOKEN}}`。放在请求头 `Authorization: Bearer {{TOKEN}}` 里，或者加在地址后面 `?token={{TOKEN}}`。
- 调用工具：`POST {{BASE}}/api/<工具名>`，请求体是参数组成的 JSON 对象；没有参数可以不带请求体。
- 只能发 GET 的环境：`GET {{BASE}}/api/<工具名>?token={{TOKEN}}&参数=值`。
- 成功时返回 `{"ok":true,"tool":"…","result":{…},"message":"…","image":"…"}`；`image` 只有截图和成绩图才有，是图片地址，直接 GET 得到。
- 失败时返回 `{"ok":false,"error":"…"}`。HTTP 状态码：400 参数不对，401 令牌不对，404 没有这个工具或图片已过期，409 当前状态不允许，504 超时。
- 程序一次只执行一个工具，单次最长 120 秒。
- 每个工具参数的 JSON Schema：`GET {{BASE}}/tools`。本说明：`GET {{BASE}}/help`。都不需要令牌。

```
curl -s -X POST {{BASE}}/api/status -H "Authorization: Bearer {{TOKEN}}"
curl -s -X POST {{BASE}}/api/play -H "Authorization: Bearer {{TOKEN}}" -H "Content-Type: application/json" -d '{"id":100001,"difficulty":"expert","auto":true}'
```

## 2. 约定

- **画面**：status 的 screen 是 `list`（开始面板）或 `live`（从游戏的加载画面到演奏结束）。
- **难度**：`easy`、`normal`、`hard`、`expert`。
- **按键**：A S D F V N J K L ; 从左到右平分判定线，用来点按和长按；上一排 Q 到 P 是同样位置的滑键。
- **成绩**：只存在本机：每首歌每个难度的最高分，和每一局的统计（含每个音符按早或按晚了多少毫秒，正 = 早，负 = 晚）。自动演奏不记录。中途退出不算完成。
- **卡组**：默认是歌曲所属乐队的五张满养成卡（没有支援卡），综合力和技能可以直接改。

## 3. 推荐流程

1. `status`，等 `ready` 为 true（第一次启动要下载主数据和资源目录）。
2. `list_songs {"query":"歌名"}` 找到编号。
3. `play {"id":编号,"difficulty":"expert","auto":true}`。每隔几秒查一次 `status`；第一次玩一首歌要下载它的文件。
4. 演奏结束后 screen 变回 `list`，用 `results` 看成绩。要分析打得怎么样，用 `stats {"action":"notes","limit":1}`。

## 4. 工具

- `status`：画面、ready、busy、message、progress、选中的歌、数据版本。
- `list_songs {query?, limit?=30}`：按歌名、乐队、作者或编号查找，新歌在前。
- `play {id, difficulty?, auto?=false}`：从开始面板开始演奏，立刻返回。
- `settings {screen?, preview?, note_speed?, timing?, mirror?, fast_slow?, judge_detail?, background_brightness?, lane_opacity?, music_volume?, note_volume?, se_volume?, voice_volume?}`：不带参数只读。screen 目前只有 `light`（轻量），MV 和 Live2D 先关闭；preview 是选歌时的试听；音量和不透明度是 0–100。下一局生效。
- `deck {power?, skills?, levels?}`：读或改卡组。power 是综合力（0 = 自动）；skills 是五个技能编号（0 = 卡片自己的），能选的在返回的 choices 里；levels 是五个技能等级（0 = 最高）。返回现在选中的歌用的成员、技能、综合力和队长技能。
- `keys {keys:[[几秒后按下, 键名, 按住几秒], …], song_time?=false}`：手动演奏时按键，立刻返回。song_time 为 true 时第一个数是歌曲的第几秒（和 status 的 song_time_ms、stats 的 time_ms 同一个时间）。键名是 A S D F V N J K L Semicolon 和 Q W E R T Y U I O P（滑键）。同时最多五根手指。
- `tap {x, y}`：演奏时点画面上的按钮。x、y 是截图里的位置（左上角 0,0，右下角 1,1）。要中断：先点右上角的暂停，截图看按钮在哪，再点。
- `results`：上一局的分数、连击、各判定数和综合力。
- `stats {action?="entries", key?, id?, limit?=20, …}`：`entries` 每首歌每个难度的次数和概况；`plays` 每局的成绩；`notes` 再加每个音符的时间、偏差、判定和种类；`show` 在面板上打开统计页（scroll、from、to、id、pooled）；`share` 生成一局的成绩图（id 不给 = 最近一局；layout `landscape`/`portrait`，theme `light`/`dark`）。
- `screenshot {width?=1280, cameras?=false}`：截取程序画面。画面全黑（窗口最小化、用户会话断开）时用 `cameras: true`，直接用游戏的相机画，没有程序自己的界面。
