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

    Public Class ImageModifierUtil
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_resourceCallbackStrings As ResourceCallbackStrings
        Public f_alphaArray As Boolean()

        Public Sub New()
            Me.jfields_ImageModifierUtil()
        End Sub

        Private Sub jfields_ImageModifierUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_resourceCallbackStrings = ResourceCallbackStrings.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstanceOrCreate() As ImageModifierUtil
        Return New ImageModifierUtil()
        End Function
    

        Public Overridable Overloads Sub setColor(ByVal unusedOriginalImage As Image, ByVal image_ As Image, ByVal imageIndex As Integer, ByVal basicColor_ As BasicColor)
        End Sub
    

        Public Overridable Overloads Sub changeColor(ByVal unusedOriginalImage As Image, ByVal image_ As Image, ByVal imageIndex As Integer, ByVal basicColor_ As BasicColor)
        End Sub
    

        Public Overridable Overloads Sub setAlpha(ByVal originalImage As Image, ByVal image_ As Image, ByVal imageIndex As Integer, ByVal alpha As Integer)
        Dim alphaF As Single = alpha
        Dim alphaFloat As Single = alphaF / 255
        Me.setAlphaF(originalImage, image_, imageIndex, alphaFloat)
        End Sub
    

        Public Overridable Overloads Sub setAlphaF(ByVal originalImage As Image, ByVal image_ As Image, ByVal imageIndex As Integer, ByVal alpha As Single)
        If Me.f_alphaArray(imageIndex) Then
            Me.f_alphaArray(imageIndex) = False
            Me.setAlpha2(originalImage, image_, imageIndex, alpha)
        End If
        End Sub
    

        Public Overridable Overloads Sub setAlpha2(ByVal originalImage As Image, ByVal image_ As Image, ByVal imageIndex As Integer, ByVal alpha As Single)
        Dim htmlImage As PlaynImage = CType(image_, PlaynImage)
        Dim canvasImage As CanvasImage = CType(htmlImage.getImage(), CanvasImage)
        Dim originalPlaynImage As Image = CType((CType(originalImage, PlaynImage)).getImage(), Image)
        Dim canvas_ As Canvas = canvasImage.canvas()
        canvas_.clear()
        canvas_.setAlpha(alpha)
        canvas_.drawImage(originalPlaynImage, 0, 0)
        End Sub
    

        Public Overridable Overloads Sub setAlpha3(ByVal image_ As Image, ByVal alpha As Single)
        Dim alphaF As Single = alpha
        Dim alphaFloat As Single = alphaF / 255
        Dim htmlImage As PlaynImage = CType(image_, PlaynImage)
        Dim canvasImage As CanvasImage = CType(htmlImage.getImage(), CanvasImage)
        Dim canvas_ As Canvas = canvasImage.canvas()
        canvas_.setAlpha(alphaFloat)
        End Sub
    

        Public Overridable Overloads Function getImageArray(ByVal originalImageArray As Image()) As Image()
        Dim size As Integer = originalImageArray.Length
        Me.f_alphaArray = New Boolean((size) - 1) {}
        Dim imageArray As Image() = New Image((size) - 1) {}
        If True Then
        Dim index As Integer = 0
        Do While index < size
            imageArray(index) = originalImageArray(index)
            Me.handleImage(imageArray, index, originalImageArray(index))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Return imageArray
        End Function
    

        Public Overridable Overloads Sub handleImage(ByVal imageArray As Image(), ByVal index As Integer, ByVal image_ As Image)
        Dim image3 As Image = CType((CType(image_, PlaynImage)).getImage(), Image)
        If image3 IsNot Nothing Then
            If (image3.isReady() OrElse ((image3.width() + image3.height()) <= 0)) OrElse (JR.sameString(image_.getName(), Me.f_resourceCallbackStrings.f_FROM_DATA)) Then
                Me.copy(imageArray, index, image_, image3)
            Else
                Dim callback_ As Callback = New ImageModifierUtil_jAnon1(Me, image_, imageArray, index, image3)
                image3.addCallback(callback_)
            End If
        Else
            Me.f_logUtil.putF(JR.str(Me.f_resourceCallbackStrings.f_NULL) & JR.str(image_.isMutable()), Me, Me.f_resourceCallbackStrings.f_HANDLE_IMAGE)
        End If
        End Sub
    

        Public Overridable Overloads Sub copy(ByVal imageArray As Image(), ByVal index As Integer, ByVal image_ As Image, ByVal image3 As Image)
        Try
            Dim image2 As Image = Image.createImageWH(image3.width(), image3.height())
            Dim graphics_ As Graphics = image2.getGraphics()
            graphics_.drawImage(image_, 0, 0, Anchor.f_TOP_LEFT)
            imageArray(index) = image2
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.putF(JR.str(Me.f_commonStrings.f_EXCEPTION_LABEL) & JR.str(Me.f_resourceCallbackStrings.f_DONE), Me, Me.f_resourceCallbackStrings.f_HANDLE_IMAGE)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub reset()
        Dim size As Integer = Me.f_alphaArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Me.f_alphaArray(index) = True
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    End Class

    Public Class ImageModifierUtil_jAnon1
        Inherits Callback
        Public jouter As ImageModifierUtil
        Public jc_image As Image
        Public jc_imageArray As Image()
        Public jc_index As Integer
        Public jc_image3 As Image

        Public Sub New(ByVal jouter As ImageModifierUtil, ByVal jc_image As Image, ByVal jc_imageArray As Image(), ByVal jc_index As Integer, ByVal jc_image3 As Image)
            MyBase.New()
            Me.jouter = jouter
            Me.jc_image = jc_image
            Me.jc_imageArray = jc_imageArray
            Me.jc_index = jc_index
            Me.jc_image3 = jc_image3
        End Sub

        Public Overloads Sub onSuccess(ByVal resource As Object)
                        Dim logUtil_ As LogUtil = LogUtil.getInstance()
                        logUtil_.putF(JR.str(Me.jouter.f_resourceCallbackStrings.f_DONE) & JR.str(Me.jc_image.getName()), Me, Me.jouter.f_resourceCallbackStrings.f_HANDLE_IMAGE)
                        Me.jouter.copy(Me.jc_imageArray, Me.jc_index, Me.jc_image, Me.jc_image3)
        End Sub

        Public Overloads Sub onFailure(ByVal e As JThrowable)
                        Dim logUtil_ As LogUtil = LogUtil.getInstance()
                        logUtil_.putF(JR.toString(New StringMaker().append(Me.jouter.f_commonStrings.f_EXCEPTION_LABEL).append(Me.jouter.f_resourceCallbackStrings.f_ERROR).append(Me.jc_image.getName())), Me, Me.jouter.f_resourceCallbackStrings.f_HANDLE_IMAGE)
        End Sub
    End Class

End Namespace

