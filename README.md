# XamDataGrid Field に ViewModel のデータをバインドする

XamDataGrid の `Field` のプロパティに、ViewModel のデータをバインドするサンプルです。
ここでは、列ごとの編集可否 (`AllowEdit`) を、ViewModel の `AllowTitleEdit` と `AllowDueEdit` にバインドしています。
`FieldBinding` を使うと、`Field` のプロパティを ViewModel のプロパティにバインドできます。

詳しい解説は、KB 記事「[XamDataGrid Field に ViewModel のデータをバインドする](https://kb.jp.infragistics.com/?p=1610)」を参照してください。

## ポイント

- [MainWindow.xaml](XamDataGrid_Field_AllowEdit/MainWindow.xaml): `Field` の `AllowEdit` に `{igDP:FieldBinding AllowTitleEdit}` を指定しています。`FieldBinding` を使えない古い版向けの代替案も、コメントで残っています。
- [MainViewModel.cs](XamDataGrid_Field_AllowEdit/ViewModel/MainViewModel.cs): 編集可否を保持する `AllowTitleEdit` (初期値 true) と `AllowDueEdit` (初期値 false) を持ちます。

## 実行方法

Visual Studio でソリューション `XamDataGrid_Field_AllowEdit.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.5 で、Infragistics WPF 19.1 のアセンブリ (`InfragisticsWPF4.*`) を参照しています。Infragistics のアセンブリはリポジトリに含めていないため、Ultimate UI for WPF をインストールするなどして、参照を解決してください。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
