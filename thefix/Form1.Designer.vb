<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        txtIn = New TextBox()
        Label3 = New Label()
        txtOut = New TextBox()
        btnCalc = New Button()
        lblResult = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(383, 169)
        Label1.Name = "Label1"
        Label1.Size = New Size(133, 24)
        Label1.TabIndex = 0
        Label1.Text = "当前库存：100"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(383, 227)
        Label2.Name = "Label2"
        Label2.Size = New Size(82, 24)
        Label2.TabIndex = 1
        Label2.Text = "入库数量"
        ' 
        ' txtIn
        ' 
        txtIn.Location = New Point(503, 227)
        txtIn.Name = "txtIn"
        txtIn.Size = New Size(150, 30)
        txtIn.TabIndex = 2
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(383, 292)
        Label3.Name = "Label3"
        Label3.Size = New Size(82, 24)
        Label3.TabIndex = 3
        Label3.Text = "出库数量"
        ' 
        ' txtOut
        ' 
        txtOut.Location = New Point(500, 286)
        txtOut.Name = "txtOut"
        txtOut.Size = New Size(150, 30)
        txtOut.TabIndex = 4
        ' 
        ' btnCalc
        ' 
        btnCalc.Location = New Point(508, 364)
        btnCalc.Name = "btnCalc"
        btnCalc.Size = New Size(155, 34)
        btnCalc.TabIndex = 5
        btnCalc.Text = "计算最新库存"
        btnCalc.UseVisualStyleBackColor = True
        ' 
        ' lblResult
        ' 
        lblResult.AutoSize = True
        lblResult.Location = New Point(383, 369)
        lblResult.Name = "lblResult"
        lblResult.Size = New Size(112, 24)
        lblResult.TabIndex = 6
        lblResult.Text = "结果等待中..."
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(11F, 24F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(lblResult)
        Controls.Add(btnCalc)
        Controls.Add(txtOut)
        Controls.Add(Label3)
        Controls.Add(txtIn)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtIn As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtOut As TextBox
    Friend WithEvents btnCalc As Button
    Friend WithEvents lblResult As Label

End Class
