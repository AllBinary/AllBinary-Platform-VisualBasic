' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class FormPaintable
        Inherits Paintable
        Public f_form As PaintableForm
    

        Public Sub New(ByVal form As PaintableForm)
        Me.f_form = form
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_form.paint(graphics_)
        End Sub
    

        Public Overridable Overloads Function getForm() As PaintableForm
        Return Me.f_form
        End Function
    End Class

End Namespace

