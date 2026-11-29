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

    Public Class TransformInfosData
        Public f_NAME As String
        Public f_GROUP As String
        Public f_ALL As String
        Public f_PREVIEW As String
        Public f_SMALL_PREVIEW As String
        Public Shared f_instance As TransformInfosData

        Shared Sub New()
            TransformInfosData.f_instance = New TransformInfosData()
        End Sub

        Private Sub jfields_TransformInfosData()
            Me.f_NAME = "TRANSFORM_INFOS_NAME"
            Me.f_GROUP = "TRANSFORM_INFOS_GROUP"
            Me.f_ALL = "TRANSFORM_INFOS_ALL"
            Me.f_PREVIEW = "TRANSFORM_INFOS_PREVIEW"
            Me.f_SMALL_PREVIEW = "TRANSFORM_INFOS_SMALL_PREVIEW"
        End Sub
    

        Public Sub New()
            Me.jfields_TransformInfosData()
        End Sub
    

        Public Shared Overloads Function getInstance() As TransformInfosData
        Return TransformInfosData.f_instance
        End Function
    End Class

End Namespace

