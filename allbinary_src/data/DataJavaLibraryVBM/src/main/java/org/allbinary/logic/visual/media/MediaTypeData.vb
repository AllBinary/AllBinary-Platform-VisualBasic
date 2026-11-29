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

    Public Class MediaTypeData
        Public f_RESIZABLE_MEDIA As String
        Public f_NOT_RESIZABLE_MEDIA As String
        Public Shared f_instance As MediaTypeData

        Shared Sub New()
            MediaTypeData.f_instance = New MediaTypeData()
        End Sub

        Private Sub jfields_MediaTypeData()
            Me.f_RESIZABLE_MEDIA = "RESIZABLE_MEDIA"
            Me.f_NOT_RESIZABLE_MEDIA = "NOT_RESIZABLE_MEDIA"
        End Sub
    

        Public Shared Overloads Function getInstance() As MediaTypeData
        Return MediaTypeData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_MediaTypeData()
        End Sub
    End Class

End Namespace

