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

    Public Class ImageUnifierCell
        Public f_width As Object
        Public f_height As Object
    

        Public Sub New(ByVal width As Object, ByVal height As Object)
        Me.setWidth(width)
        Me.setHeight(height)
        End Sub
    

        Public Overridable Overloads Function getWidth() As Object
        Return Me.f_width
        End Function
    

        Public Overridable Overloads Sub setWidth(ByVal width As Object)
        Me.f_width = width
        End Sub
    

        Public Overridable Overloads Function getHeight() As Object
        Return Me.f_height
        End Function
    

        Public Overridable Overloads Sub setHeight(ByVal height As Object)
        Me.f_height = height
        End Sub
    End Class

End Namespace

