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

    Public Class MediaDataFactory
        Public f_AVI As MediaData
        Public f_BMP As MediaData
        Public f_CEL As MediaData
        Public f_FITS As MediaData
        Public f_FLI As MediaData
        Public f_GBR As MediaData
        Public f_GIF As MediaData
        Public f_GIH As MediaData
        Public f_JPG As MediaData
        Public f_PIX As MediaData
        Public f_PNG As MediaData
        Public f_PNM As MediaData
        Public f_PSD As MediaData
        Public f_PSP As MediaData
        Public f_PS As MediaData
        Public f_SGI As MediaData
        Public f_SWF As MediaData
        Public f_TGA As MediaData
        Public f_TIFF As MediaData
        Public f_WMF As MediaData
        Public Shared f_instance As MediaDataFactory

        Shared Sub New()
            MediaDataFactory.f_instance = New MediaDataFactory()
        End Sub

        Public Sub New()
            Me.jfields_MediaDataFactory()
        End Sub

        Private Sub jfields_MediaDataFactory()
            Me.f_AVI = New MediaData("avi")
            Me.f_BMP = New MediaData("bmp")
            Me.f_CEL = New MediaData("cel")
            Me.f_FITS = New MediaData("fits")
            Me.f_FLI = New MediaData("fli")
            Me.f_GBR = New MediaData("gbr")
            Me.f_GIF = New MediaData("gif")
            Me.f_GIH = New MediaData("gih")
            Me.f_JPG = New MediaData("jpg")
            Me.f_PIX = New MediaData("pix")
            Me.f_PNG = New MediaData("png")
            Me.f_PNM = New MediaData("pnm")
            Me.f_PSD = New MediaData("psd")
            Me.f_PSP = New MediaData("psp")
            Me.f_PS = New MediaData("ps")
            Me.f_SGI = New MediaData("SGI")
            Me.f_SWF = New MediaData("swf")
            Me.f_TGA = New MediaData("tga")
            Me.f_TIFF = New MediaData("tiff")
            Me.f_WMF = New MediaData("wmf")
        End Sub
    

        Public Shared Overloads Function getInstance() As MediaDataFactory
        Return MediaDataFactory.f_instance
        End Function
    End Class

End Namespace

