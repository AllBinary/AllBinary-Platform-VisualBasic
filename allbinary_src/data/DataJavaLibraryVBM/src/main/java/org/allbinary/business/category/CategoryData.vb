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

    Public Class CategoryData
        Public f_PARENT As String
        Public f_NAME As String
        Public f_PATH As String
        Public f_LABEL As String
        Public f_VIEW As String
        Public f_LEVEL As String
        Public f_REQUEST As String
        Public f_ROOTCATEGORY As String
        Public f_UNCRYPTED_EXTENSION As String
        Public f_ENCRYPTED_EXTENSION As String
        Public Shared f_instance As CategoryData

        Shared Sub New()
            CategoryData.f_instance = New CategoryData()
        End Sub

        Private Sub jfields_CategoryData()
            Me.f_PARENT = "CATEGORY_PARENT"
            Me.f_NAME = "CATEGORY_NAME"
            Me.f_PATH = "CATEGORY_PATH"
            Me.f_LABEL = "CATEGORY_LABEL"
            Me.f_VIEW = "CATEGORY_VIEW_CATEGORY"
            Me.f_LEVEL = "CATEGORY_LEVEL"
            Me.f_REQUEST = "request"
            Me.f_ROOTCATEGORY = "Category"
            Me.f_UNCRYPTED_EXTENSION = CommonDataFileStrings.getInstance().f_UNCRYPTED_EXTENSION
            Me.f_ENCRYPTED_EXTENSION = CommonDataFileStrings.getInstance().f_ENCRYPTED_EXTENSION
        End Sub
    

        Public Shared Overloads Function getInstance() As CategoryData
        Return CategoryData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_CategoryData()
        End Sub
    End Class

End Namespace

