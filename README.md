# vi_text_editor

Windows向けの軽量テキストエディターです。EmEditor／サクラエディタに近いGUIとファイル操作を持ち、基本操作はvi/Vim系キーバインドで行います。

現在のアプリ版は **v0.1.56** です。

## 主な特徴

- .NET 10 + WinForms + Scintilla5.NET
- Windows x64自己完結版に加え、別PCへEXE 1個だけコピーできるsingle-file版を配布
- GitHub ReleasesのLatestからversion付きSingle-file EXE / Portable ZIPを誰でもダウンロード可能
- Windowsの「既定のアプリ」「プログラムから開く」から渡されるファイルを起動時に開く
- 既に起動中の場合は二重起動せず、渡されたファイルを既存ウィンドウの新規タブで開く
- Explorerからウィンドウへファイルをドラッグ＆ドロップして新規タブで開く
- テキスト内の `http://` / `https://` URLを入力・貼り付け・削除に追従して青色・下線付きリンク表示し、シングルクリックで既定ブラウザから開く
- 通常利用時は.NETの別途インストール不要
- NORMAL / INSERT / COMMANDを中心としたvi操作
- 日本語IME、UTF-8 / UTF-8 BOM / Shift_JIS / UTF-16、CRLF / LF対応
- 複数タブ、最近使ったファイル、Large Fileモード
- JSON整形、Markdownプレビュー、拡張子別シンタックス強調
- バイナリビューア、文字コード別TEXT表示、vi風移動・検索
- 右下に1始まりの `X=桁 / Y=行` 座標表示
- 既定は編集モード。必要な場合だけ参照モードを明示的にON

## 開発方針

1. 人が自然言語で要件を伝える
2. AIが必要なソースコードを最小差分で修正する
3. AIがハーネス／ガードレールに従って回帰テストする
4. **バージョン変更を含むPRでは、AIがREADME.mdの変更履歴へその版の変更点を追記する**
5. AIがGitHubへPull Requestを作成する
6. 人がPull Requestを確認する
7. 問題なければ人がAIへマージを依頼する
8. AIがPull Requestをマージする
9. versioned merge後、Release workflowが `vX.Y.Z` タグとGitHub Releaseを自動作成しLatestとして公開する
10. AIがLatest ReleaseにSingle-file EXE / Portable ZIPが公開されたことを確認する

## 変更履歴

### v0.1.56

- `Ctrl+Shift+C` でCSVビューアが起動しない場合がある問題を修正
- リリース用Windowsバイナリーを v0.1.56 として再生成

### v0.1.55

- Vimの `utf_class_buf()` に近いUnicode wordクラス判定へ変更
- ひらがな、カタカナ、CJK漢字、記号、絵文字などのクラスが切り替わる位置をword境界として処理
- `文章です。次のテスト` を `文章` / `です` / `。` / `次` / `の` / `テスト` に分離
- `cw`、`dw`、`w/b/e` で共通の分類処理を利用し、判定のずれを防止
- Coreテストと実ScintillaのWindowsスモークテストを追加

### v0.1.54

- Ubuntu Linuxのviに合わせ、ASCII英数字・アンダースコアと日本語などの非ASCII文字を別wordとして判定
- `aaテストbbb1.test` では `aa`、`テスト`、`bbb1`、`.`、`test` をそれぞれ独立したwordとして処理
- `cw`、`dw`、`w/b/e` のすべてへ同じ境界判定を適用
- 混在文字列のCoreテストとWindows実Scintillaスモークテストを追加

### v0.1.53

- `ツール > XMLビューア`（`Ctrl+Shift+X`）を追加し、XMLを要素・属性・テキスト・CDATA・コメントの階層ツリーで表示
- 元XMLの編集内容を200ミリ秒のデバウンス後にビューアへリアルタイム反映
- `j/k`、`h/l`、`gg/G`、`Ctrl+F/B/D/U`、`/ ? n/N`、`:set ic/noic` のvi操作に対応
- XML解析エラーの行・位置を表示し、DTD／外部エンティティを無効化
- XML解析の単体テストとWindows実画面スモークテストを追加

### v0.1.52

- `cw`、`ce`、`dw` と `w/b/e` のword判定をUTF-8のバイト単位からUnicode文字単位へ修正
- Vimと同様に英数字・アンダースコア・日本語などのキーワード文字列と、記号文字列を別wordとして判定
- 日本語上で `h/l` を使用してもUTF-8文字の途中へカーソルが入らないようにし、`r` が必ずカーソル位置の1文字だけを置換するよう改善
- 英数字、記号、日本語、絵文字を対象としたCoreテストと実際のScintillaを使うWindowsスモークテストを追加

### v0.1.51

- v0.1.50で通常EnterのMarkdown箇条書きオートインデントが動作しなくなる回帰を修正
- 通常Enterの既存処理をv0.1.49相当へ復元し、`Shift+Enter` の同階層継続を完全に独立した処理へ分離
- 通常Enterでは2文字深い `- `、`Shift+Enter` では同じ位置の `- ` となる動作を継続検証

### v0.1.50

- Markdownの内容がある箇条書き行で `Shift+Enter` を押すと、階層を深くせず現在行と同じインデント位置へ `- ` を挿入
- 通常のEnterによる2文字深い階層への自動インデントと、空の箇条書き行を終了する既存動作は維持
- ルート階層とネスト階層の `Shift+Enter` をWindowsスモークテストへ追加

### v0.1.49

- `設定 > 一般設定` に、CSVビューアの全列を列名・全行データの幅に合わせて省略せず表示する切替を追加
- 設定変更を開いているCSVビューアへ即時反映し、従来のコンパクト表示との切替に対応
- CSVビューアで `^`（Shift+`6`）を押すと、`$` と逆に現在行の先頭列へ移動するviキーバインドを追加

### v0.1.48

- `ツール > CSVビューア`（`Ctrl+Shift+C`）を追加し、現在のCSVテキストを列番号付きの表形式タブで表示
- カンマ／タブ／セミコロン区切りを自動判定し、引用符内の区切り文字、複数行フィールド、`""` エスケープに対応
- 行番号、列幅調整、列の並べ替え、縦横スクロール、元CSV編集時のリアルタイム更新に対応
- CSVビューアで `h/j/k/l`、`gg/G`、`0/$`、`Ctrl+F/B/D/U`、`/ ? n/N`、`:set ic/noic` を利用可能
- CSV解析の単体テストと、Windows上の表生成・viセル移動スモークテストを追加

### v0.1.47

- `設定 > 一般設定` ダイアログを拡大し、各設定項目と操作ボタンの余白を改善
- OK／キャンセルボタンを固定座標から専用の下部レイアウト領域へ移し、Windowsの表示倍率やフォント拡大時にも潰れにくい配置へ変更
- 操作ボタンの高さと幅を広げて視認性を改善

### v0.1.46

- `設定 > 一般設定` に「起動時に前回開いていたファイルを自動的に開く」を追加
- 従来動作との互換性を保つため既定値はONとし、変更内容は次回起動時から適用
- OFFの場合もウィンドウ位置・サイズの復元と終了時のワークスペース保存は継続

### v0.1.45

- Markdownの内容がある箇条書き行でEnterを押すと、次の階層へインデント付きの `- ` を確実に自動挿入
- Markdownの空の箇条書き行でEnterを押すと、その行のインデントと `-` を削除し、空行の行頭へカーソルを移動
- 実際の `.md` ファイル、INSERTモード、Enterキーイベントを通すWindowsスモークテストへ強化

### v0.1.44

- Markdownで文字を含む箇条書き行からEnterを押した場合、従来どおり次行へインデント付きの `- ` を自動挿入する動作を復旧
- 空の箇条書き行でEnterを押した場合だけ、現在行のインデント、`-`、後続空白を削除して箇条書きを終了
- 実際のScintillaエディター上で「内容ありの自動継続」と「空項目の終了」を検証するWindowsスモークテストを追加
- アプリ終了時に開いているファイル、タブ順、選択中のファイル、ウィンドウ位置・サイズ・最大化状態を保存し、次回起動時に復元
- Explorerやコマンドラインからファイルを指定した場合は、前回のワークスペースを復元したうえで指定ファイルを開いて選択

### v0.1.43

- Markdownの空の箇条書き行（例: `  - `）でEnterを押した場合、インデント、`-`、後続空白を削除して行頭へ戻るよう改善
- 内容が入力済みの箇条書きでは、従来どおり2文字下げた `- ` の自動継続を維持
- 空の箇条書き判定について、インデント、タブ、通常行、内容のある箇条書きのCore単体テストを追加

### v0.1.42

- `:q`、`:q!`、`:wq`、`:x` などで最後のファイルを閉じた場合、空の「無題」タブを作らずアプリを終了
- 最後のタブを閉じる際の処理を遅延実行し、コマンド入力処理中のフォーム破棄との競合を防止

### v0.1.41

- 最近使ったファイルの既定表示件数を15件から20件へ拡張
- ウィンドウ最上部のタイトルバーに、現在開いているファイルのフルパスを表示
- `設定 > 一般設定` から、最近使ったファイルの表示件数（1～100件）、フルパス表示、起動時のファイル復元のON/OFFを変更可能
- 設定を `%APPDATA%\\vi_text_editor\\settings.json` に保存し、次回起動時にも適用

### v0.1.40

- ステータスバーの「編集／参照」表示の右隣に、現在のフォントサイズをpt単位で表示
- `Ctrl+マウスホイール`によるズーム変更時、フォントサイズ表示をリアルタイム更新

### v0.1.39

- `_` の太線が行下端で細くならないよう、下側の描画領域を拡張
- `_` に通常線と太線を重ね、前バージョンより明確に太く表示

### v0.1.38

- 等幅日本語フォントで細く表示される `_` に太い下線インジケーターを重ね、視認性を改善
- `_` の入力・削除時にも強調表示を動的に更新

### v0.1.37

- Markdownの空の箇条書き（`-` / `- ` / 空白だけを伴う `-`）で改行した場合は、次行へ自動的に `- ` を付与しないよう変更
- 内容が入力済みの箇条書きでは、従来どおり2文字下げた `- ` の自動継続を維持
- 空の箇条書き、空白・タブだけの箇条書きをCore単体テストへ追加
- INSERTモードでTabキーを押した際のインデント幅を、半角空白4文字から2文字へ変更

### v0.1.36

- Markdown Viewer内の `http://` / `https://` リンクをクリックすると、Viewer内ではなくWindowsの既定Webブラウザで開くよう改善
- `.md` / `.markdown` のINSERTモードで、行頭が `- ` の行を改行すると、元のインデントから2文字下げて `- ` を自動挿入
- Markdown編集内容を150ミリ秒のデバウンス後にViewerへリアルタイム反映し、連続入力中の過剰な再描画を抑制
- Markdown箇条書きの自動継続について、インデント、タブ、非箇条書き行をCore単体テストで検証

### v0.1.35

- `~` の対象が英字・全角ひらがな・全角カタカナ以外でも、本文を変更せずカーソルを右へ1文字移動
- 漢字、数字、記号、空白、日本語UTF-8文字で無変換の右移動を検証
- `~` による右移動は現在行の末尾を越えず、次行へ移動しない
- 無変換の `~` では直前の変更履歴を上書きせず、`.` は以前の変更を引き続き繰り返す

### v0.1.34

- NORMALモードで `r` の後に入力した1文字を使い、カーソル位置の1文字を置換
- `r` は日本語を含むUTF-8文字を途中で分断せず、改行は置換対象外として処理
- `~`（JISキーボードではShift+`^`）で英字の大文字／小文字を相互変換
- 特別対応として、`~` で全角ひらがな／カタカナを相互変換（例：`か` ⇔ `カ`、`が` ⇔ `ガ`、`ゔ` ⇔ `ヴ`）
- `r` と `~` の変更を `.` で繰り返し可能にし、Undo単位へ統合
- 単独の `^` は従来どおり行の最初の非空白文字へ移動
- JIS／US配列の物理キー位置ではなく、実際に入力された `~` を判定

### v0.1.33

- 既存の `cw/cW/ce/cE` と `dw/dW/de/dE` に回数指定を適用し、`c2w`、`d3e` などへ対応
- 後方単語motionの `db/dB`、`cb/cB` と、行頭motionの `d0/d^`、`c0/c^` を追加
- 文字範囲yankの `yw/yW/ye/yE/yb/yB/y0/y^/y$` を追加
- `Y` を `yy` と同じ現在行の行単位yankとして追加
- 回数付きdelete/changeを `.` で同じ回数のまま繰り返せるよう対応
- operator、レジスタ、貼り付け、繰り返しをCore回帰テストで検証

### v0.1.32

- NORMALモードの `J`（Shift+J）で、現在行と次行をvi/Vim方式で結合
- `J` は改行と次行先頭のインデントを除去し、必要な場合だけ半角空白を1つ挿入
- `gJ` は横方向の空白を変更せず、改行だけを除去して行を結合
- `.` による直前の `J` / `gJ` の繰り返しに対応
- LF／CRLF、空行、最終行、閉じ丸括弧、インデントを含む結合動作のCore回帰テストを追加

### v0.1.31

- Markdown lexerのリンク全体スタイルを通常文字色へ戻し、`[UiBank](https://example.com)（説明）`ではURL部分だけを青色・下線付きで表示
- Markdownリンクの表示名、角括弧、丸括弧、URL後の日本語をURL強調表示から除外
- 起動直後の未編集・空の`無題`タブが1つだけある場合、実ファイルを開いた後に自動削除
- 編集済みまたは文字入力済みの`無題`タブは自動削除せず保護
- タブ見出しをマウスでドラッグ＆ドロップして並べ替える操作を追加
- Windows実ScintillaでMarkdown URL範囲を検査し、無題タブ置換とタブ並べ替えをPortable／Single-file版で検査するスモークテストを追加

### v0.1.30

- NORMALモードで `d4d` のような `d{行数}d` を追加し、指定行数を削除すると同時に無名レジスタへ行単位で保存
- `d{行数}d` で削除した複数行を `p` / `P` で貼り付け可能にし、`.` による同じ行数の削除繰り返しにも対応
- change系を `cw` / `cW` / `ce` / `cE` / `c$` / `C` / `cc` へ拡張し、対象削除後にINSERTモードへ移行
- `cw` で単語全体を削除して入力文字へ置き換える実利用シナリオと、行数付き削除・ヤンク・貼り付けのCore回帰テストを追加

### v0.1.29

- ScintillaNETの文字位置とScintillaネイティブAPIのUTF-8バイト位置を混在させていた不具合を修正
- 日本語を含む複数行文書でも、URLとは別の行、Markdownリンクの表示名、行頭の空白へ青色・下線がずれないよう改善
- URLクリック判定もネイティブ位置からUTF-16文字位置へ正しく変換し、日本語の後にあるURLを確実に開くよう修正
- 実際のScintillaコントロール上で、日本語・Markdown・複数URLの全バイトに対する装飾範囲を検査するWindowsスモークテストを追加

### v0.1.28

- URL装飾範囲をScintilla自身のUTF-16位置変換で計算し、日本語やMarkdown書式が混在しても `http://` / `https://` の先頭から末尾だけを正確に装飾
- Markdownの箇条書きと `[表示名](https://example.com)` 形式で、行頭の空白、リスト記号、表示名、末尾の閉じ括弧をURL装飾へ含めないよう修正
- Markdownリンクの表示名にもURLが書かれている場合、表示名側とリンク先側を別々のURLとして検出
- 文書全体の装飾解除にもScintillaのネイティブ文書長を使用し、編集後の古い下線が残らないよう改善
- Markdown箇条書き、生URL、リンク表記、複数URLの厳密な検出範囲をCore単体テストへ追加

### v0.1.27

- テキスト内の `http://` / `https://` URLを、HTMLリンクのような青色・下線付き表示へ変更
- ファイル読込に加え、入力・貼り付け・削除の直後にURL表示を動的更新
- 装飾にはScintillaの表示用インジケーターを使用し、文書内容、保存データ、変更状態、Undo履歴を変更しない構成を採用
- 編集時は変更行と隣接行だけを再判定し、キー入力ごとの文書全体走査を回避
- 日本語を含む行でもUTF-8バイト位置へ変換し、URL範囲だけを正確に装飾
- 従来のURLシングルクリックによる既定ブラウザ起動と、URL上の手形ポインターを維持

### v0.1.26

- 開いたテキスト内の `http://` / `https://` URLを左シングルクリックすると、Windowsの既定ブラウザで開く機能を追加
- URL上ではマウスポインターを手の形へ変更し、クリック可能であることを表示
- URL以外のクリックによるキャレット移動と、マウスドラッグによる範囲選択は従来どおり維持
- 日本語がURLより前にある行でも、ScintillaのUTF-8位置と.NET文字位置の差を補正して正しいURLを判定
- URL直後の句読点や閉じ括弧を除外し、URL内部で対応している括弧は保持
- URL検出をCoreサービスとして分離し、日本語混在、句読点、括弧、HTTPS大文字表記、URL外クリックの単体テストを追加

### v0.1.25

- 名前付きMutexでvi_text_editorの通常起動をユーザーセッション内の1インスタンスに統一
- 起動中にExplorerのダブルクリック／「プログラムから開く」で渡されたファイルを、名前付きPipe経由で既存ウィンドウへ転送
- 既存ウィンドウは受信したファイルを新規タブで開き、最小化中の場合は通常表示へ復帰
- 複数ファイル、スペースを含むパス、既に開いているファイルの重複タブ抑止に対応
- Explorerからvi_text_editorへファイルをドラッグ＆ドロップし、新規タブとして開く操作に対応
- Pipeを現在のWindowsユーザーだけに制限し、無効なパス／不正メッセージで既存プロセスが終了しないよう防御
- CIへ実プロセス2個を使った既存インスタンス受信スモークテストを追加

### v0.1.24

- Windows Explorer / 「プログラムから開く」/ 既定アプリから渡されるファイルパスを起動時に開くよう対応
- スペースを含むパスに対応し、複数ファイルが渡された場合は複数タブで開く
- 起動対象ファイルがある場合は余分な空タブを作成しない
- `--startup-open-smoke-test` を追加し、実際のファイルパスを通常版／Single-file版EXEへ渡すCI検証を追加
- `.github/workflows/release.yml` を追加
- versioned PRがmainへマージされた後、`ViTextEditor.csproj` のVersionから `vX.Y.Z` タグを自動作成
- Release前にCore tests、Windows build、通常版／Single-file版publish、実起動、Windows Shell相当のファイルオープンを再検証
- `vi_text_editor-vX.Y.Z-win-x64.exe` と `vi_text_editor-vX.Y.Z-win-x64.zip` をGitHub Release Assetsへ自動登録
- 新しいReleaseをLatestとして公開し、同一versionのReleaseが既に存在する場合は重複公開しない
- 今後「マージしてください」の後はRelease workflow完了とLatest Release Assetsまで確認する運用へ変更

### v0.1.23

- v0.1.22のsingle-file EXEが一部環境で起動直後に終了し、GUIが表示されない問題への対策を追加
- .NET single-fileが自己展開した `Scintilla.dll` / `Lexilla.dll` の実配置先を起動時に探索
- Scintillaコントロール生成前に `ScintillaNativeLibrary.SatelliteDirectory` を設定
- `NATIVE_DLL_SEARCH_DIRECTORIES` を優先し、通常のアプリ配置先と `%TEMP%\.net\...` もフォールバック探索
- `--startup-smoke-test` を追加し、ワークスペースとScintilla初期化まで実際に行う起動検証経路を追加
- GitHub Actionsでフォルダー版／single-file版の両方を実際に起動し、startup smoke test成功を必須化
- Single-file EXEが存在するだけではなく、実際に起動可能であることを配布前に検証する運用へ強化

### v0.1.22

- Windows x64のsingle-file self-contained配布を追加
- `vi_text_editor.exe` 1ファイルだけを別PCへコピーして実行可能
- Scintilla等のネイティブライブラリをEXEへ同梱し、必要時にWindowsの一時領域へ自己展開
- CIでsingle-file出力が `vi_text_editor.exe` 1ファイルだけであることを検証
- GitHub Actionsへ `vi_text_editor-win-x64-single-file` Artifactを追加
- ローカル生成用 `publish_windows_single_file.cmd` を追加
- 従来のフォルダー型 `vi_text_editor-win-x64` 配布も継続

### v0.1.21

- エラー／警告ダイアログ表示時のWindows標準効果音を抑止
- `MessageBoxIcon.Error` / `MessageBoxIcon.Warning` をアプリ共通ラッパーで無音化
- エラー／警告のメッセージ本文とボタン構成は従来どおり維持
- Information / Questionなど通常の情報表示・確認ダイアログの意味は変更しない

### v0.1.20

- Markdown Viewerで `:` COMMAND入力を正式対応
- `:set ic` / `:set noic` / `:set ic?` をMarkdown Viewerから実行可能
- Markdown Viewerの `:` `/` `?` 開始判定をOEMキーコードではなく実際に入力された文字で処理し、JIS／USキーボード配列差へ対応
- COMMAND入力中は画面下部の入力欄と `COMMAND` ステータスを表示
- `Ctrl+PageDown` / `Ctrl+PageUp` を次／前タブへの切替として追加
- `Ctrl+PageDown/PageUp` と既存の `Ctrl+Tab/Ctrl+Shift+Tab` を埋め込みViewerより優先して処理
- キーボードでタブを切り替えた後、選択されたEditor / Markdown Viewer / Large File Viewer本文へ明示的にフォーカス
- Markdown Viewerのスクロール後でもタブ切替キーを安定して利用できるよう改善

### v0.1.19

- 起動時の既定を参照モードから**編集モード**へ変更
- `Ctrl+Shift+J` / `Ctrl+Shift+M` をワークスペース側で一元処理し、現在選択中タブだけを対象化
- JSON整形で日本語を `\uXXXX` 化せず、そのまま読みやすく保持
- Markdown Viewerへ `j/k`, `Ctrl+F/B`, `Ctrl+D/U`, `gg/G` を追加
- Markdown Viewerへ `/`, `?`, `n`, `N` 検索と `:set ic` / `:set noic` を追加
- Markdown Viewerではブラウザ標準ショートカットよりvi操作を優先
- `Ctrl+マウスホイール` のズームをデバウンスし、連続再描画による波打ちを抑制
- ズーム時にテキスト編集画面の表示先頭行、Markdown Viewerのスクロール比率を可能な限り維持

### v0.1.18

- v0.1.17で発生した `:` COMMANDモード入力回帰を修正
- JISキーボードで `:` が `;` motionとして誤認され得るOEMキー依存処理を撤廃
- `:` `/` `?` は従来のCOMMAND/検索入力を必ず優先
- JSON整形の参照モード判定を `Scintilla.ReadOnly` ではなく実際の参照モード状態に修正
- 参照モードOFFなのにReadOnlyが残った場合は編集可能状態へ復旧して整形

### v0.1.17

- compactな1行JSONの整形を回帰テスト化
- 厳密JSON解析失敗時のみ、文字列外のBOM、Unicode空白、数値符号直後の空白、Unicode符号を安全に正規化
- quoted stringの内容は補正対象外
- Vim 9.2 `motion.txt` を基準に主要カーソル移動を拡張
- `%` で `()[]{}` の対応括弧へ移動、`N%` でファイル内割合位置へ移動
- `f/F/t/T`, `;/,`, `ge/gE`, `(`/`)`, `{`/`}`, `H/M/L`, `+/-/_/|`, `Ctrl+E/Y` を追加
- `5j`, `3w`, `10G`, `50%`, `3|`, `2gg` など数値プレフィックス対応

### v0.1.16

- X/Y座標表示をToolStripStatusLabelから分離
- StatusStrip右端へ通常のWinForms Labelとして重ね、ToolStrip overflowに依存しない構造へ変更
- リサイズやカーソル移動でも右下の `X=... Y=...` を維持

### v0.1.15

- StatusStripのスペーサーを整理し、座標表示を右端へ固定
- 拡張子別シンタックス強調を追加
- Markdown、JSON、XML、C#、Python、JavaScript、TypeScript、YAMLに対応
- Markdownの `#`〜`######` 見出しを太字・サイズ差で強調
- Save Asで拡張子が変わった場合もハイライトを再判定

### v0.1.14

- COMMAND入力中の `:q` / `:q!` / `:wq` / `:x` 等で埋め込みタブを閉じた際の `ObjectDisposedException` を修正
- 埋め込みMainFormのCloseを次のWinForms UIメッセージへ遅延
- 右下座標表示を `X=桁  Y=行` の1始まりへ統一

### v0.1.13

- 64MiB以上のファイルを自動的にLarge Fileモードへ切替
- `RandomAccess.Read` と疎な行チェックポイントにより、巨大ファイルを全文メモリ展開せず閲覧
- Large Fileモードへ `j/k`, `Ctrl+F/B`, `Ctrl+D/U`, `gg/G`, `/ ? n N`, `:set ic/noic` を追加
- 複数タブを追加。各タブでテキストバッファ、Undo履歴、vi状態を分離
- `Ctrl+T`, `Ctrl+W`, `Ctrl+Tab`, `Ctrl+Shift+Tab` を追加
- 最近使ったファイルを `%APPDATA%\vi_text_editor\recent-files.json` に既定で最大20件保存（設定で1～100件）
- `Ctrl+Shift+J` でJSON整形
- `Ctrl+Shift+M` でMarkdownプレビューを別タブ表示

### v0.1.12

- `:set ic` / `:set ignorecase`、`:set noic`、`:set ic?` を追加
- 通常検索とバイナリTEXT検索で共通のignorecaseを利用
- 通常検索の `\c` / `\C` override対応
- `:q`, `:q!`, `:w`, `:w!`, `:wq`, `:x`, `:e`, `:e!`, `:e#`, `:saveas` を追加
- `:d` / `:delete`、`:s` / `:substitute`、`:&` を追加
- COMMAND履歴と検索履歴を分離し、`↑/↓` で再利用
- `:w ファイル名` をVimに合わせ「コピー書き出し」に変更し、現在バッファ名を変える場合は `:saveas` を使用

### v0.1.11

- COMMANDモードとNORMALモードで無名レジスタを共有
- `:y3` 等でyankした内容をNORMALの `p/P` から利用可能
- NORMALの `yy` を `:put` から利用可能
- バイナリモードへ `j/k`, `Ctrl+F/B`, `Ctrl+D/U`, `gg/G`, `/ ? n N` を追加
- バイナリ検索へ文字コード対応TEXT検索と `hex:4D 5A 90` 形式のRAW HEX検索を追加
- 検索をストリーミング化し、ファイル全体をメモリ展開しない方式を維持

### v0.1.10

- バイナリビューアのASCII列をTEXT列へ変更
- `自動判定 / UTF-8 / Shift_JIS / UTF-16 LE / UTF-16 BE / ASCII` を選択可能
- BOM優先、次にUTF-8妥当性、最後にShift_JIS候補という自動判定
- 日本語対応等幅フォントを優先
- `:y3`, `:y 3`, `:yank 3`, `:y a 3` のcount yankを追加

### v0.1.9

- Vimの `.` で直前の変更を繰り返す機能を追加
- `p/P`, `x`, `dd`, delete/change、INSERT入力、IME確定入力、Backspaceをrepeat可能に拡張
- vi移動・削除で全文 `Text` を毎回取得しないようScintillaネイティブ位置APIへ移行
- Scintillaの表示キャッシュを改善
- 仮想化バイナリビューアを追加
- `OFFSET / HEX / ASCII(TEXT)` を1行16バイトで表示し、`RandomAccess.Read` を利用

### v0.1.8

- `dw/dW`, `de/dE`, `d$`, `D` を追加
- deleteした文字列を無名レジスタへ保持
- `:e!`, `:e#`, `:q!`, `:w` などExファイル操作を追加
- alternate file管理を追加
- Windows x64自己完結ZIPをマージ後に提示する運用をハーネスへ追加

### v0.1.7

- `cw/cW/ce/cE/c$` を追加し、削除後INSERTへ入るchange操作を実装
- changeで削除した文字列を無名レジスタへ保持
- ScintillaのSavePointを利用してDirty状態を追跡
- Undoで保存時点へ戻るとタイトルの `*` を消し、Redoで離れると再表示

### v0.1.6

- `^` を行の最初の非空白文字への移動として安定化
- COMMANDモード `:` と `:行番号` / `:$` を整備
- Ex形式の `:[range]y[ank] [register]` と `:[line]pu[t] [register]` を追加
- 名前付きレジスタと、大文字レジスタへの追記を追加
- 参照モードでは移動・検索・yankを許可し、putを抑止
- 行・桁表示の計算をScintillaネイティブAPIへ変更し、応答性を改善
- `Ctrl+D/U`, `/ ? n N` などv0.1.5で進めた機能を正式統合

### v0.1.5（v0.1.6へ統合された中間開発版）

- `Ctrl+D` / `Ctrl+U` の半画面移動
- `Ctrl+F` / `Ctrl+B` でカーソルも画面移動へ追従
- `/` / `?` 検索と `n/N` の繰り返し
- `:行番号` による行ジャンプ
- COMMAND入力欄の基盤を追加

この版の作業は後続のPR #6で **v0.1.6** としてまとめて正式マージされました。

### v0.1.4

- NORMALをブロックカーソル、INSERTを3px幅の縦カーソルへ変更
- `BIZ UDGothic` を優先する日本語等幅フォント選択
- `w/b` をVimのword境界に近づけ、`W/B` を追加
- `Ctrl+F/B` のページ移動を追加

### v0.1.3

- 誤編集防止用の参照モードを追加。当時は既定ON
- 参照モード中はScintillaをReadOnly化し、vi編集・Undo/Redoを抑止
- ファイル読込・新規作成直後にUndoバッファをリセット
- Undoを繰り返してもファイル読込前の空文書へ戻らないよう下限を設定

※ v0.1.19で既定は編集モードへ変更され、参照モードは任意でONにする方式になりました。

### v0.1.2

- ScintillaのIME interactionを `SC_IME_INLINE` に設定
- 日本語IMEの変換中文字列をキャレット位置へ直接描画
- Scintillaのハンドル再生成時にもIME設定を再適用

### v0.1.1

- Windows x64 self-contained publishを追加
- GitHub Actionsで `vi_text_editor-win-x64` Artifactを自動生成
- `run_windows.cmd` が配布版EXEを優先して起動
- `publish_windows_portable.cmd` を追加
- 通常利用では.NET Runtime / SDKを別途インストールせず実行可能

### v0.1.0

- 初期実装
- .NET 10 + WinForms + Scintilla5.NET 7.0.0
- viキー処理を `ViTextEditor.Core` へ分離
- NORMAL / INSERT、`h j k l`, `w b e`, `0 ^ $`, `gg G`
- `x`, `dd`, `yy`, `p/P`, `u`, `Ctrl+R`, `i/a/o/O`
- INSERT中はIME/Scintillaへ通常入力を渡す設計
- UTF-8 / UTF-8 BOM / UTF-16 / Shift_JISの読み込み・保存
- 未保存変更の終了確認
- ハーネス、Definition of Done、Known Issues、GitHub Actionsを導入

## 現在利用できる主なvi操作

| キー | 操作 |
|---|---|
| `Esc` | NORMALモード |
| `i` / `a` | INSERTモード |
| `o` / `O` | 下／上に行を追加してINSERT |
| `h` `j` `k` `l` | カーソル移動 |
| `0` / `^` / `$` | 行頭 / 最初の非空白 / 行末 |
| `w/b/e`, `W/B/E`, `ge/gE` | word / WORD単位移動 |
| `%` | `()[]{}` の対応括弧へ移動。数値付き `N%` はファイル内割合位置 |
| `f/F/t/T` | 行内の指定文字へ移動 |
| `;` / `,` | 直前のf/F/t/Tを同方向 / 逆方向に繰り返す |
| `(` / `)` | 前 / 次の文へ移動 |
| `{` / `}` | 前 / 次の段落へ移動 |
| `H/M/L` | 画面上 / 中央 / 下へ移動 |
| `+/-/_/|` | 行・桁単位の移動 |
| `Ctrl+F/B` | 約1画面下 / 上 |
| `Ctrl+D/U` | 約半画面下 / 上 |
| `Ctrl+E/Y` | 画面を1行スクロール |
| `gg/G` | ファイル先頭 / 最終行 |
| `J` / `gJ` | 次行を空白調整あり / 空白調整なしで現在行へ結合 |
| `r` + 1文字 | カーソル位置の1文字を、次に入力した文字へ置換 |
| `~`（JIS: Shift+`^`） | 英字の大小文字、または全角ひらがな／カタカナを相互変換 |
| `/文字列` / `?文字列` / `n` / `N` | 検索と繰り返し |
| `cw/cW/ce/cE/cb/cB/c0/c^/c$` | 対象範囲をchangeしてINSERT。word系は回数指定可 |
| `dw/dW/de/dE/db/dB/d0/d^/d$`, `D`, `dd` | 対象範囲をdelete。word系は回数指定可 |
| `x`, `yy/Y`, `yw/yW/ye/yE/yb/yB/y0/y^/y$`, `p/P` | 1文字削除 / yank / paste |
| `.` | 直前の変更を繰り返す |
| `u` / `Ctrl+R` | Undo / Redo |
| `5j`, `3w`, `10G`, `2gg` 等 | 数値プレフィックス付き移動 |

## `:` COMMANDモード

NORMALモードで `:` を押すと画面下部のCOMMAND入力欄へ移ります。

| コマンド | 動作 |
|---|---|
| `:set ic` / `:set ignorecase` | 検索時に大文字・小文字を区別しない |
| `:set noic` / `:set noignorecase` | 大文字・小文字を区別する |
| `:set ic?` | `ignorecase` の現在値を表示 |
| `:q` / `:q!` | 通常終了 / 未保存変更を破棄して終了 |
| `:w` / `:w!` | 現在ファイルを保存 |
| `:w ファイル名` | 指定ファイルへコピーを書き出し。現在バッファ名は変更しない |
| `:saveas ファイル名` / `:saveas! ファイル名` | 保存後、現在バッファのファイル名も変更 |
| `:wq` / `:wq!` | 保存して終了 |
| `:x` / `:xit` | 変更がある場合だけ保存して終了 |
| `:e ファイル名` | 指定ファイルを開く。未保存変更がある場合は拒否 |
| `:e! ファイル名` / `:e!` | 強制的に開く / 現在ファイルを再読込 |
| `:e#` | alternate fileを開く |
| `:120` / `:$` | 指定行 / 最終行へ移動 |
| `:y3` / `:y a 3` | カーソル行から複数行をyank |
| `:5y a` / `:5,10y a` / `:%y a` | 指定行または範囲をyank |
| `:pu a` / `:20pu a` / `:0pu a` | レジスタ内容をput |
| `:d` / `:2,5delete` | 現在行 / 範囲を削除してレジスタへ保存 |
| `:s/foo/bar/` | 現在行の最初の一致を置換 |
| `:%s/foo/bar/g` | 全行で全一致を置換 |
| `:&` | 直前のsubstituteを繰り返す |

`substitute` は.NET正規表現を用いたVim互換の基本サブセットです。Vim固有の正規表現構文を完全に再現するものではありません。

## タブと最近使ったファイル

- `Ctrl+T`: 新しいタブ
- `Ctrl+W`: 現在のタブを閉じる
- `Ctrl+Tab` / `Ctrl+PageDown`: 次のタブ
- `Ctrl+Shift+Tab` / `Ctrl+PageUp`: 前のタブ
- キーボードでタブ切替後は選択されたタブ本文へフォーカス
- 最近使ったファイルは既定で最大20件保存（設定で1～100件に変更可能）

## Large Fileモード

64MiB以上のファイルは自動的に読み取り専用Large Fileモードで開きます。`RandomAccess.Read` と疎な行インデックスを利用し、ファイル全体を巨大なbyte配列やstringへ展開しません。

利用可能な主な操作:

- `j/k`
- `Ctrl+F/B`
- `Ctrl+D/U`
- `gg/G`
- `/ ? n N`
- `:set ic` / `:set noic`

## JSON整形

`Ctrl+Shift+J` または `ツール > JSONを整形` を使用します。

- compactな1行JSONに対応
- 現在の改行コードを維持
- 日本語は `\uXXXX` にせず読みやすい文字のまま保持
- 参照モードでは変更しない
- 軽微な機械生成JSONの表記揺れは、quoted stringを変更しない範囲で補正して再解析

## Markdownプレビュー

`Ctrl+Shift+M` または `ツール > Markdownプレビュー` で別タブに表示します。元のMarkdown本文は変更せず、編集内容はViewerへリアルタイムに反映されます。Viewer内のリンクはWindowsの既定Webブラウザで開きます。

Viewerでも基本操作をviに統一しています。

- `j/k`
- `Ctrl+F/B`
- `Ctrl+D/U`
- `gg/G`
- `/ ? n N`
- `:` でCOMMAND入力
- `:set ic` / `:set noic` / `:set ic?`
- `Ctrl+PageDown/PageUp` または `Ctrl+Tab/Ctrl+Shift+Tab` で他タブへ移動

`:` `/` `?` はキーボード配列依存のOEMキーコードではなく、実際に入力された文字で判定します。

## XMLビューア

`Ctrl+Shift+X` または `ツール > XMLビューア` で別タブに表示します。要素、属性、テキスト、CDATA、コメント、処理命令を階層ツリーとして確認でき、元XMLの編集内容はリアルタイムに反映されます。

- `j/k`: 前後の表示ノードへ移動
- `h/l`: 折りたたみ／親へ移動、展開／子へ移動
- `gg/G`: 先頭／末尾ノードへ移動
- `Ctrl+F/B`, `Ctrl+D/U`: 1画面／半画面移動
- `/ ? n N`: ノード文字列を検索
- `:set ic` / `:set noic`: 検索時の大文字・小文字設定

安全のためDTDと外部エンティティは解析しません。XMLが不正な場合は、エラーの行番号と位置をビューアに表示します。

## シンタックス強調

現在は以下を拡張子から自動判定します。

- Markdown: `.md`, `.markdown`
- JSON: `.json`, `.jsonl`
- XML: `.xml`, `.xaml`, `.svg`
- C#: `.cs`, `.csx`
- Python: `.py`, `.pyw`
- JavaScript: `.js`, `.jsx`, `.mjs`, `.cjs`
- TypeScript: `.ts`, `.tsx`
- YAML: `.yaml`, `.yml`

Markdownの見出しは太字・サイズ差で強調します。ハイライト処理は文書本文とUndo履歴を変更しません。

## バイナリモード

`表示 > バイナリモード`、または `ファイル > バイナリとして開く...` でRAWバイトを閲覧できます。

- `OFFSET / HEX / TEXT` の3列
- 1行16バイト
- TEXT文字コード: 自動判定 / UTF-8 / Shift_JIS / UTF-16 LE / UTF-16 BE / ASCII
- DataGridView VirtualMode + `RandomAccess.Read`
- 日本語対応等幅フォントを優先

主なvi操作:

- `j/k`
- `Ctrl+F/B`
- `Ctrl+D/U`
- `gg/G`
- `/文字列`, `?文字列`, `n/N`
- `/hex:4D 5A 90`
- `:set ic` / `:set noic`

## Windowsで通常利用する方法（.NETのインストール不要）

一般利用者にはGitHub Releasesの **Latest** から取得する方法を推奨します。

- Latest Release: `https://github.com/hnamaizawa/vi_text_editor/releases/latest`
- 推奨: `vi_text_editor-vX.Y.Z-win-x64.exe` — 1ファイルだけで動作するSingle-file版
- 代替: `vi_text_editor-vX.Y.Z-win-x64.zip` — 従来のフォルダー型自己完結版
- どちらも別途.NET Runtime / SDKをインストールする必要はありません

GitHub ActionsのArtifactにも開発確認用として `vi_text_editor-win-x64-single-file` / `vi_text_editor-win-x64` を残しますが、一般配布はRelease Assetsを使用します。

### `.txt` をダブルクリックしてvi_text_editorで開く

v0.1.24以降はWindowsから渡されたファイルパスを起動時に開きます。最初にWindows側でvi_text_editorを既定アプリとして選択してください。

1. Latest ReleaseからSingle-file EXEを取得する
2. `C:\Tools\vi_text_editor\vi_text_editor.exe` など、今後も変えない固定パス・固定ファイル名へコピーする
3. `.txt` ファイルを右クリック → **プログラムから開く** → **別のプログラムを選択**
4. **PCでアプリを選択する** から上記 `vi_text_editor.exe` を指定する
5. 「常にこのアプリを使う」に相当する選択肢を有効にする

以後は `.txt` のダブルクリックで対象ファイルがvi_text_editorに渡され、そのファイルを開きます。スペースを含むパスにも対応します。複数ファイルを一度に渡された場合は複数タブで開きます。v0.1.25以降、vi_text_editorが既に起動中なら別ウィンドウは作らず、既存ウィンドウの新規タブで開きます。

### 起動中のウィンドウへドラッグ＆ドロップする

Explorerでファイルを選び、起動中のvi_text_editorのタブまたは編集領域へドラッグ＆ドロップすると、新規タブで開きます。複数ファイルの同時ドロップにも対応し、既に同じファイルが開かれている場合は既存タブを選択します。

Windowsの既定アプリ設定はEXEのフルパスを保持するため、更新時も `C:\Tools\vi_text_editor\vi_text_editor.exe` を新しいSingle-file EXEで**同じ場所に上書き**する方法を推奨します。

## GitHub Releaseの自動公開

v0.1.24以降、versioned PRが `main` へマージされるとRelease workflowが起動します。同じversionのReleaseがまだ存在しない場合、次の処理を自動で実行します。

1. Core tests / Windows build
2. Portable版 / Single-file版をpublish
3. 両方のEXEで通常起動スモークテスト
4. 両方のEXEへスペースを含む `.txt` パスを渡すWindows Shell相当のオープンスモークテスト
5. プロジェクトVersionと同じ `vX.Y.Z` タグを作成
6. version付きSingle-file EXE / Portable ZIPをRelease Assetsへ登録
7. ReleaseをLatestとして公開

同じversionのReleaseが既に存在するmain更新では、重複Releaseを作成しません。

## ソースコードから開発・起動する方法

```bat
git clone https://github.com/hnamaizawa/vi_text_editor.git
cd vi_text_editor
run_windows.cmd
```

既にclone済みの場合:

```bat
cd C:\temp\vi_text_editor
git pull
run_windows.cmd
```

フォルダー型の自己完結版をローカル生成:

```bat
publish_windows_portable.cmd
```

1ファイル版をローカル生成:

```bat
publish_windows_single_file.cmd
```

## 回帰テスト

```bat
check_harness.cmd
```

Core単体テストのみ:

```bat
dotnet test tests\ViTextEditor.Core.Tests\ViTextEditor.Core.Tests.csproj
```
