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

    Public Class ScrollMapEvent
        Inherits AllBinaryEventObject
        Public f_dx As Integer
        Public f_dy As Integer
    

        Public Sub New(ByVal anyType As Object)
            MyBase.New(anyType)
        
        End Sub
    

        Public Overridable Overloads Sub setDx(ByVal dx As Integer)
        Me.f_dx = dx
        End Sub
    

        Public Overridable Overloads Function getDx() As Integer
        Return Me.f_dx
        End Function
    

        Public Overridable Overloads Sub setDy(ByVal dy As Integer)
        Me.f_dy = dy
        End Sub
    

        Public Overridable Overloads Function getDy() As Integer
        Return Me.f_dy
        End Function
    

        Public Overridable Overloads Sub setDxDy(ByVal dx As Integer, ByVal dy As Integer)
        Me.f_dx = dx
        Me.f_dy = dy
        End Sub
    End Class

End Namespace

