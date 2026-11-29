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
        Public f_playnUtil As HTMLPlaynUtil
        Public f_alphaArray As Boolean()

        Public Sub New()
            Me.jfields_ImageModifierUtil()
        End Sub

        Private Sub jfields_ImageModifierUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_resourceCallbackStrings = ResourceCallbackStrings.getInstance()
            Me.f_playnUtil = HTMLPlaynUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstanceOrCreate() As ImageModifierUtil
        Return New ImageModifierUtil()
        End Function
    

        Public Overridable Overloads Sub setColor(ByVal unusedOriginalImage As Image, ByVal image As Image, ByVal imageIndex As Integer, ByVal basicColor As BasicColor)
        End Sub
    

        Public Overridable Overloads Sub changeColor(ByVal unusedOriginalImage As Image, ByVal image As Image, ByVal imageIndex As Integer, ByVal basicColor As BasicColor)
        End Sub
    

        Public Overridable Overloads Sub setAlpha(ByVal originalImage As Image, ByVal image As Image, ByVal imageIndex As Integer, ByVal alpha As Integer)
        Dim alphaF As Single = alpha
        Dim alphaFloat As Single = alphaF / 255
        Me.setAlphaF(originalImage, image, imageIndex, alphaFloat)
        End Sub
    

        Public Overridable Overloads Sub setAlphaF(ByVal originalImage As Image, ByVal image As Image, ByVal imageIndex As Integer, ByVal alpha As Single)
        If Me.f_alphaArray(imageIndex) Then
            Me.f_alphaArray(imageIndex) = False
            Me.setAlpha2(originalImage, image, imageIndex, alpha)
        End If
        End Sub
    

        Public Overridable Overloads Sub setAlpha2(ByVal originalImage As Image, ByVal image As Image, ByVal imageIndex As Integer, ByVal alpha As Single)
        Dim htmlImage As PlaynImage = CType(image, PlaynImage)
        Dim canvasImage As ImageImpl = CType(htmlImage.getImage(), ImageImpl)
        Dim originalPlaynImage As CoreImage = CType((CType(originalImage, PlaynImage)).getImage(), CoreImage)
        Dim canvas As Canvas = Me.f_playnUtil.getCanvas(canvasImage)
        canvas.clear()
        canvas.setAlpha(alpha)
        canvas.draw(originalPlaynImage, 0, 0)
        End Sub
    

        Public Overridable Overloads Sub setAlpha3(ByVal image As Image, ByVal alpha As Single)
        Dim alphaF As Single = alpha
        Dim alphaFloat As Single = alphaF / 255
        Dim htmlImage As PlaynImage = CType(image, PlaynImage)
        Dim canvasImage As ImageImpl = CType(htmlImage.getImage(), ImageImpl)
        Dim canvas As Canvas = Me.f_playnUtil.getCanvas(canvasImage)
        canvas.setAlpha(alphaFloat)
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
    

        Public Overridable Overloads Sub handleImage(ByVal imageArray As Image(), ByVal index As Integer, ByVal image As Image)
        Dim image3 As CoreImage = CType((CType(image, PlaynImage)).getImage(), CoreImage)
        If image3 IsNot Nothing Then
            If (image3.isReady() OrElse ((image3.width() + image3.height()) <= 0)) OrElse (JR.sameString(image.getName(), Me.f_resourceCallbackStrings.f_FROM_DATA)) Then
                Me.copy(imageArray, index, image, image3)
            Else
                Dim callback As Callback = New ImageCopyCallback(Me, imageArray, index, image, image3)
                image3.addCallback(callback)
            End If
        Else
            Me.f_logUtil.putF(JR.str(Me.f_resourceCallbackStrings.f_NULL) & JR.str(image.isMutable()), Me, Me.f_resourceCallbackStrings.f_HANDLE_IMAGE)
        End If
        End Sub
    

        Public Overridable Overloads Sub copy(ByVal imageArray As Image(), ByVal index As Integer, ByVal image As Image, ByVal image3 As CoreImage)
        Try
            Dim image2 As Image = Image.createImageWH(CInt(image3.width()), CInt(image3.height()))
            Dim graphics As Graphics = image2.getGraphics()
            graphics.drawImage(image, 0, 0, Anchor.f_TOP_LEFT)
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

    Public Class ImageCopyCallback
        Implements Callback
        Public f_imageModifierUtil As ImageModifierUtil
        Public f_imageArray As Image()
        Public f_index As Integer
        Public f_image As Image
        Public f_image3 As CoreImage
        

        Public Sub New(ByVal imageModifierUtil As ImageModifierUtil, ByVal imageArray As Image(), ByVal index As Integer, ByVal image As Image, ByVal image3 As CoreImage)
            Me.f_imageModifierUtil = imageModifierUtil
            Me.f_imageArray = imageArray
            Me.f_index = index
            Me.f_image = image
            Me.f_image3 = image3
        End Sub
        

        Public Overridable Overloads Sub onSuccess(ByVal resource As Object)
            Dim logUtil As LogUtil = LogUtil.getInstance()
            Dim resourceCallbackStrings As ResourceCallbackStrings = Me.f_imageModifierUtil.f_resourceCallbackStrings
            logUtil.putF(JR.str(resourceCallbackStrings.f_DONE) & JR.str(Me.f_image.getName()), Me, resourceCallbackStrings.f_HANDLE_IMAGE)
            Me.f_imageModifierUtil.copy(Me.f_imageArray, Me.f_index, Me.f_image, Me.f_image3)
        End Sub
        

        Public Overridable Overloads Sub onFailure(ByVal e As JThrowable)
            Dim logUtil As LogUtil = LogUtil.getInstance()
            Dim resourceCallbackStrings As ResourceCallbackStrings = Me.f_imageModifierUtil.f_resourceCallbackStrings
            logUtil.put(JR.toString(New StringMaker().append(Me.f_imageModifierUtil.f_commonStrings.f_EXCEPTION_LABEL).append(resourceCallbackStrings.f_ERROR).append(Me.f_image.getName())), Me, resourceCallbackStrings.f_HANDLE_IMAGE, e)
        End Sub

        Private Sub jimpl_Callback_dispose_1() Implements Callback.dispose
            Throw New JUnsupportedOperationException()
        End Sub

        Private Function jimpl_Callback_getAddress_2() As Long Implements Callback.getAddress
            Throw New JUnsupportedOperationException()
        End Function
    End Class

End Namespace

