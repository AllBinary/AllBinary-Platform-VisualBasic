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

    Public Class ErrorData
        Public f_NAME As String
        Public f_TEXT As String
        Public Shared f_instance As ErrorData

        Shared Sub New()
            ErrorData.f_instance = New ErrorData()
        End Sub

        Private Sub jfields_ErrorData()
            Me.f_NAME = "ERROR_NAME"
            Me.f_TEXT = "ERROR_TEXT"
        End Sub
    

        Public Shared Overloads Function getInstance() As ErrorData
        Return ErrorData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ErrorData()
        End Sub
    End Class

End Namespace

