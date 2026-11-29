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

    Public Class PathData
        Public f_OFFSET As Integer
        Public Shared f_instance As PathData

        Shared Sub New()
            PathData.f_instance = New PathData()
        End Sub

        Public Sub New()
            Me.jfields_PathData()
        End Sub

        Private Sub jfields_PathData()
            Me.f_OFFSET = 400
        End Sub
    

        Public Shared Overloads Function getInstance() As PathData
        Return PathData.f_instance
        End Function
    End Class

End Namespace

