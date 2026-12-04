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

    Public Class ImageScaleUtil
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_anchor As Integer
        Public f_imageBasicArrayList As BasicArrayList
        Public f_scaledImageBasicArrayList As BasicArrayList
        Public f_scaleXBasicArrayList As BasicArrayList
        Public f_scaleYBasicArrayList As BasicArrayList
        Public Shared f_instance As ImageScaleUtil

        Shared Sub New()
            ImageScaleUtil.f_instance = New ImageScaleUtil()
        End Sub

        Private Sub jfields_ImageScaleUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_anchor = Anchor.f_TOP_LEFT
            Me.f_imageBasicArrayList = New BasicArrayListD()
            Me.f_scaledImageBasicArrayList = New BasicArrayListD()
            Me.f_scaleXBasicArrayList = New BasicArrayListD()
            Me.f_scaleYBasicArrayList = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageScaleUtil
        Return ImageScaleUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ImageScaleUtil()
        End Sub
    

        Public Overridable Overloads Function createImage2(ByVal imageCache_ As ImageCache, ByVal originalImage As Image, ByVal scaleNominatorX As Single, ByVal scaleDenominatorX As Single, ByVal scaleNominatorY As Single, ByVal scaleDenominatorY As Single, ByVal cached As Boolean) As Image
        Return Me.createImage3(imageCache_, originalImage, scaleNominatorX, scaleDenominatorX, scaleNominatorY, scaleDenominatorY, cached, True)
        End Function
    

        Public Overridable Overloads Function createImage3(ByVal imageCache_ As ImageCache, ByVal originalImage As Image, ByVal scaleNominatorX As Single, ByVal scaleDenominatorX As Single, ByVal scaleNominatorY As Single, ByVal scaleDenominatorY As Single, ByVal cached As Boolean, ByVal mutable As Boolean) As Image
        Dim scaleX As Single = scaleNominatorX / scaleDenominatorX
        Dim scaleY As Single = scaleNominatorY / scaleDenominatorY
        Return Me.createImage(imageCache_, originalImage, scaleX, scaleY, cached)
        End Function
    

        Public Overridable Overloads Function createImage(ByVal imageCache_ As ImageCache, ByVal originalImage As Image, ByVal scaleX As Single, ByVal scaleY As Single, ByVal cached As Boolean) As Image
        Dim originalAndroidImage As AndroidImageInterface = CType(originalImage, AndroidImageInterface)
        Dim originalBitmap As Bitmap = originalAndroidImage.getBitmap()
        Dim width As Integer = JR.d2i((originalBitmap.getWidth() * scaleX))
        Dim height As Integer = JR.d2i((originalBitmap.getHeight() * scaleY))
        Dim index As Integer = Me.f_imageBasicArrayList.indexOf(originalImage)
        Dim alreadyAvailable As Boolean = False
        If index >= 0 Then
            Dim scaleX2Float As Object = CObj(Me.f_scaleXBasicArrayList.[get](index))
            Dim scaleX2 As Single = JR.floatValue(scaleX2Float)
            Dim scaleY2Float As Object = CObj(Me.f_scaleYBasicArrayList.[get](index))
            Dim scaleY2 As Single = JR.floatValue(scaleY2Float)
            If (scaleX2 = scaleX) AndAlso (scaleY2 = scaleY) Then
                alreadyAvailable = True
            End If
        End If
        If alreadyAvailable Then
            Return CType(Me.f_scaledImageBasicArrayList.[get](index), Image)
        Else
            Dim scaledImage As Image = Me.getScaledImage(imageCache_, originalImage, scaleX, scaleY, width, height, cached)
            Me.f_imageBasicArrayList.add(originalImage)
            Me.f_scaledImageBasicArrayList.add(scaledImage)
            Me.f_scaleXBasicArrayList.add(scaleX)
            Me.f_scaleYBasicArrayList.add(scaleY)
            Return scaledImage
        End If
        End Function
    

        Public Overloads Function getScaledImage(ByVal imageCache_ As ImageCache, ByVal originalImage As Image, ByVal scaleX As Single, ByVal scaleY As Single, ByVal width As Integer, ByVal height As Integer, ByVal cached As Boolean) As Image
        Dim image_ As Image = NullImage.f_NULL_IMAGE
        If cached Then
            image_ = imageCache_.[get](JR.getClass(Me), width, height)
        Else
            image_ = imageCache_.[get](Me.f_commonStrings.f_CREATE_IMAGE, width, height)
        End If
        If image_.isMutable() Then
            Dim matrix_ As Matrix = New Matrix()
            Me.scale(image_, matrix_, scaleX, scaleY)
            image_.getGraphics().drawImage(originalImage, 0, 0, Me.f_anchor)
            Return image_
        Else
            Throw JR.toThrow(New JException("Not Mutable"))
        End If
        End Function
    

        Public Overloads Sub scale(ByVal image_ As Image, ByVal matrix_ As Matrix, ByVal scaleX As Single, ByVal scaleY As Single)
        matrix_.setScale(scaleX, scaleY)
        Dim canvas_ As Canvas = (CType(image_, AndroidImageInterface)).getCanvas()
        canvas_.concat(matrix_)
        End Sub
    End Class

End Namespace

