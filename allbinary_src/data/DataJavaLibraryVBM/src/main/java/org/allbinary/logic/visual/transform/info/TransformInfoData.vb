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

    Public Class TransformInfoData
        Public f_PARENT As String
        Public f_MAPPED As String
        Public f_NAME As String
        Public f_DESCRIPTION As String
        Public f_CATEGORY As String
        Public f_OBJECTFILENAME As String
        Public f_OBJECT As String
        Public f_OBJECTCONFIGFILENAME As String
        Public f_OBJECTCONFIG As String
        Public f_TEMPLATEFILENAME As String
        Public f_TEMPLATE As String
        Public f_DATAFILENAME As String
        Public f_DATA As String
        Public f_LABEL As String
        Public f_OWNER As String
        Public f_PARTIAL As String
        Public Shared f_instance As TransformInfoData

        Shared Sub New()
            TransformInfoData.f_instance = New TransformInfoData()
        End Sub

        Private Sub jfields_TransformInfoData()
            Me.f_PARENT = "TRANSFORM_INFO_PARENT"
            Me.f_MAPPED = "TRANSFORM_INFO_MAPPED"
            Me.f_NAME = "TRANSFORM_INFO_NAME"
            Me.f_DESCRIPTION = "TRANSFORM_INFO_DESCRIPTION"
            Me.f_CATEGORY = "TRANSFORM_INFO_CATEGORY"
            Me.f_OBJECTFILENAME = "TRANSFORM_INFO_OBJECTFILENAME"
            Me.f_OBJECT = "TRANSFORM_INFO_OBJECT"
            Me.f_OBJECTCONFIGFILENAME = "TRANSFORM_INFO_OBJECTCONFIGFILENAME"
            Me.f_OBJECTCONFIG = "TRANSFORM_INFO_OBJECTCONFIG"
            Me.f_TEMPLATEFILENAME = "TRANSFORM_INFO_TEMPLATEFILENAME"
            Me.f_TEMPLATE = "TRANSFORM_INFO_TEMPLATE"
            Me.f_DATAFILENAME = "TRANSFORM_INFO_DATAFILENAME"
            Me.f_DATA = "TRANSFORM_INFO_DATA"
            Me.f_LABEL = "TRANSFORM_INFO_LABEL"
            Me.f_OWNER = "OWNER_" & JR.str(Me.f_NAME)
            Me.f_PARTIAL = "PARTIAL_" & JR.str(Me.f_NAME)
        End Sub
    

        Public Shared Overloads Function getInstance() As TransformInfoData
        Return TransformInfoData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_TransformInfoData()
        End Sub
    End Class

End Namespace

