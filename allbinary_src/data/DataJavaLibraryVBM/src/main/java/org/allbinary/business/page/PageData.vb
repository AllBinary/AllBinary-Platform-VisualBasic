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

    Public Class PageData
        Public f_NAME As String
        Public Shared f_instance As PageData

        Shared Sub New()
            PageData.f_instance = New PageData()
        End Sub

        Private Sub jfields_PageData()
            Me.f_NAME = "PAGE_NAME"
        End Sub
    

        Public Shared Overloads Function getInstance() As PageData
        Return PageData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_PageData()
        End Sub
    End Class

End Namespace

