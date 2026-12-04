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

    Public Class FormTypeFactory
        Public f_UNK As String
        Public f_NULL_FORM_TYPE As FormType
        Public f_TEMP_HORIZONTAL_FORM As FormType
        Public f_HORIZONTAL_FORM As FormType
        Public f_VERTICAL_CENTER_FORM As FormType
        Public Shared f_instance As FormTypeFactory

        Shared Sub New()
            FormTypeFactory.f_instance = New FormTypeFactory()
        End Sub

        Public Sub New()
            Me.jfields_FormTypeFactory()
        End Sub

        Private Sub jfields_FormTypeFactory()
            Me.f_UNK = "Unknown FormType"
            Me.f_NULL_FORM_TYPE = New FormType(StringUtil.getInstance().f_NULL_STRING)
            Me.f_TEMP_HORIZONTAL_FORM = New FormType("TempHorizontal")
            Me.f_HORIZONTAL_FORM = New FormType("Horizontal")
            Me.f_VERTICAL_CENTER_FORM = New FormType("Vertical")
        End Sub
    

        Public Shared Overloads Function getInstance() As FormTypeFactory
        Return FormTypeFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getFormType() As FormType
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        Dim formType_ As FormType = Nothing
        If displayInfo.isPortrait() Then
            formType_ = Me.f_VERTICAL_CENTER_FORM
        Else
            formType_ = Me.f_HORIZONTAL_FORM
        End If
        Return formType_
        End Function
    End Class

End Namespace

