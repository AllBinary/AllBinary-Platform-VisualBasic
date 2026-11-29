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

    Public Class AbPathData
        Public f_EXTENSION_SEP As String
        Public f_SEPARATORCHAR As Char
        Public f_SEPARATOR As String
        Public Shared f_instance As AbPathData

        Shared Sub New()
            AbPathData.f_instance = New AbPathData()
        End Sub

        Private Sub jfields_AbPathData()
            Me.f_EXTENSION_SEP = CommonSeps.getInstance().f_PERIOD
            Me.f_SEPARATORCHAR = "/"c
            Me.f_SEPARATOR = CommonSeps.getInstance().f_FORWARD_SLASH
        End Sub
    

        Public Shared Overloads Function getInstance() As AbPathData
        Return AbPathData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_AbPathData()
        End Sub
    End Class

End Namespace

