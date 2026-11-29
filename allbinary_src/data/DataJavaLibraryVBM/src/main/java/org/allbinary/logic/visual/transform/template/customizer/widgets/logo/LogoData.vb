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

    Public Class LogoData
        Public f_NAME As String
        Public f_IMAGEPATH As String
        Public f_IMAGEFILENAME As String
        Public f_IMAGE As String
        Public Shared f_instance As LogoData

        Shared Sub New()
            LogoData.f_instance = New LogoData()
        End Sub

        Private Sub jfields_LogoData()
            Me.f_NAME = "LOGO_NAME"
            Me.f_IMAGEPATH = "LOGO_IMAGE_PATH"
            Me.f_IMAGEFILENAME = "LOGO_IMAGE_FILE_NAME"
            Me.f_IMAGE = "LOGO_IMAGE"
        End Sub
    

        Public Shared Overloads Function getInstance() As LogoData
        Return LogoData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_LogoData()
        End Sub
    End Class

End Namespace

