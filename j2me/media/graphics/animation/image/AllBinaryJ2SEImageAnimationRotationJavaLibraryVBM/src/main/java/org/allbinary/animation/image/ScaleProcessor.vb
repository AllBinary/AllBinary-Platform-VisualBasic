' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class ScaleProcessor
        Inherits ScaleBaseProcessor
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_imageScaleUtil As ImageScaleUtil
        Public Shared f_instanceC As ScaleProcessor

        Shared Sub New()
            ScaleProcessor.f_instanceC = New ScaleProcessor()
        End Sub

        Public Sub New()
            Me.jfields_ScaleProcessor()
        End Sub

        Private Sub jfields_ScaleProcessor()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_imageScaleUtil = ImageScaleUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As ScaleBaseProcessor
        Return ScaleProcessor.f_instanceC
        End Function
    

        Public Overloads Overrides Sub update(ByVal originalImage As Image, ByVal originalImageArray As Image(), ByVal ximageToShowArray As Image(), ByVal unused As Integer, ByVal scaleX As Single, ByVal scaleY As Single, ByVal maxScaleX As Single, ByVal maxScaleY As Single)
        Try
            Me.f_imageScaleUtil.scale2(originalImage, originalImageArray, ximageToShowArray, unused, scaleX, scaleY, maxScaleX, maxScaleY)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_UPDATE, e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

