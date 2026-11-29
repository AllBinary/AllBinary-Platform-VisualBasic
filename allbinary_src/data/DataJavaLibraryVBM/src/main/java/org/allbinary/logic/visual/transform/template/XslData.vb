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

    Public Class XslData
        Public f_NAME As String
        Public f_ROOT_IMPORT_URI As String
        Public Shared f_instance As XslData

        Shared Sub New()
            XslData.f_instance = New XslData()
        End Sub

        Private Sub jfields_XslData()
            Me.f_NAME = "XSL_NAME"
            Me.f_ROOT_IMPORT_URI = "ROOT_IMPORT_URI"
        End Sub
    

        Public Shared Overloads Function getInstance() As XslData
        Return XslData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_XslData()
        End Sub
    End Class

End Namespace

