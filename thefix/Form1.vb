Public Class Form1
    Dim CurrentStock As Integer = 100

    Private Sub btnCalc_Click(sender As Object, e As EventArgs) Handles btnCalc.Click
        ' ======= 修复后的代码 =======

        Dim InQty As Integer = 0
        Dim OutQty As Integer = 0

        ' 修复点 1：防呆设计 (Try...Catch 或 TryParse)
        ' 使用 Integer.TryParse 是比 Try...Catch 更优雅的方法，但在工业老代码里 Try...Catch 更常见
        Try
            ' 尝试将文本转换为数字
            If txtIn.Text <> "" Then InQty = CInt(txtIn.Text)
            If txtOut.Text <> "" Then OutQty = CInt(txtOut.Text)
        Catch ex As Exception
            ' 如果报错，弹窗提示，而不是让程序崩溃
            MessageBox.Show("请输入正确的数字格式！错误信息：" & ex.Message, "输入错误")
            Exit Sub ' 退出程序，不再往下执行
        End Try

        ' 修复点 2：修正逻辑错误
        ' 正确的公式：库存 = 库存 + 入库 - 出库
        ' 也可以在这里加个逻辑判断：库存不能为负数
        Dim TempStock As Integer = CurrentStock + InQty - OutQty

        If TempStock < 0 Then
            MessageBox.Show("警告：出库数量大于当前库存，无法执行！", "库存不足")
        Else
            CurrentStock = TempStock
            lblResult.Text = "最新库存：" & CurrentStock.ToString()

            ' 这是一个好习惯：计算完清空输入框
            txtIn.Text = ""
            txtOut.Text = ""
        End If

    End Sub
End Class