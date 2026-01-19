<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.Etiqueta = New System.Windows.Forms.Label()
        Me.Botón = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Etiqueta
        '
        Me.Etiqueta.AutoSize = True
        Me.Etiqueta.Location = New System.Drawing.Point(387, 107)
        Me.Etiqueta.Name = "Etiqueta"
        Me.Etiqueta.Size = New System.Drawing.Size(0, 13)
        Me.Etiqueta.TabIndex = 0
        '
        'Botón
        '
        Me.Botón.Location = New System.Drawing.Point(313, 283)
        Me.Botón.Name = "Botón"
        Me.Botón.Size = New System.Drawing.Size(143, 23)
        Me.Botón.TabIndex = 0
        Me.Botón.Text = "Mostrar Mensaje"
        Me.Botón.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Botón)
        Me.Controls.Add(Me.Etiqueta)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Etiqueta As Label
    Friend WithEvents Botón As Button
End Class
