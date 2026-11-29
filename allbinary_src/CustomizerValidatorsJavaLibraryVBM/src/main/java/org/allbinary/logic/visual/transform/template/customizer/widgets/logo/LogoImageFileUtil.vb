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

    Public Class LogoImageFileUtil
        Public f_directory As Directory
        Public f_fileName As String
        Public f_imageFileAbPath As AbPath

        Private Sub jfields_LogoImageFileUtil()
            Me.f_directory = Directory.getInstance()
        End Sub
    

        Public Sub New(ByVal imageAbPath As AbPath, ByVal imageFile As String)
            Me.jfields_LogoImageFileUtil()
        Me.f_fileName = imageFile
        Me.f_imageFileAbPath = imageAbPath
        End Sub
    

        Public Overridable Overloads Sub saveFiles(ByVal fileItem As FileItem)
        If Me.f_fileName Is Nothing Then
            Throw JR.toThrow(New JException("Image File Name Was Null"))
        End If
        If Not (Me.f_directory.create(Me.f_imageFileAbPath)) Then
            Throw JR.toThrow(New JException("Unable to save file to non creatable directory"))
        End If
        Dim originalImageFile As AbFile = AbFile.createAbFile(JR.str(JR.toString(Me.f_imageFileAbPath)) & JR.str(Me.f_fileName))
        originalImageFile.createNewFile()
        FileUtil.getInstance().write(New ByteArrayInputStream(fileItem.[get]()), originalImageFile)
        End Sub
    End Class

End Namespace

