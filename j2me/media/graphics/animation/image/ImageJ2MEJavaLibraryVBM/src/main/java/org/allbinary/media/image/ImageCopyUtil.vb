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

    Public Class ImageCopyUtil
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_imageCreationUtil As ImageCreationUtil
        Public f_anchor As Integer
        Public f_gameFeatureFactory As GameFeatureFactory
        Public f_features As Features
        Public f_NO_COPY As String
        Public Shared f_instance As ImageCopyUtil

        Shared Sub New()
            ImageCopyUtil.f_instance = New ImageCopyUtil()
        End Sub

        Private Sub jfields_ImageCopyUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_imageCreationUtil = ImageCreationUtil.getInstance()
            Me.f_anchor = Anchor.f_TOP_LEFT
            Me.f_gameFeatureFactory = GameFeatureFactory.getInstance()
            Me.f_features = Features.getInstance()
            Me.f_NO_COPY = "J2ME does not need to copy images after initial loading"
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageCopyUtil
        Return ImageCopyUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ImageCopyUtil()
        End Sub
    

        Public Overridable Overloads Function createImageForRotation(ByVal originalImage As Image) As Image
        Return Me.createImage(originalImage)
        End Function
    

        Public Overridable Overloads Function createImage(ByVal originalImage As Image) As Image
        If Not (Me.f_features.isFeature(Me.f_gameFeatureFactory.f_POST_IMAGE_LOADING_MODIFICATION)) Then
            Me.f_logUtil.put(Me.f_NO_COPY, Me, Me.f_commonStrings.f_CONSTRUCTOR, New JException())
            Return originalImage
        End If
        Dim image_ As Image = Me.f_imageCreationUtil.createImageWH(originalImage.getWidth(), originalImage.getHeight())
        If image_.isMutable() Then
            image_.getGraphics().drawImage(originalImage, 0, 0, Me.f_anchor)
            Return image_
        Else
            Throw JR.toThrow(New JException("Not Mutable"))
        End If
        End Function
    

        Public Overridable Overloads Function createImageScale(ByVal originalImage As Image, ByVal canvasScale As Single, ByVal resize As Boolean) As Image
        If Not (Me.f_features.isFeature(Me.f_gameFeatureFactory.f_POST_IMAGE_LOADING_MODIFICATION)) Then
            Me.f_logUtil.put(Me.f_NO_COPY, Me, Me.f_commonStrings.f_CONSTRUCTOR, New JException())
            Return originalImage
        End If
        Dim newWidth As Integer = JR.d2i((originalImage.getWidth() * canvasScale))
        Dim newHeight As Integer = JR.d2i((originalImage.getHeight() * canvasScale))
        If resize Then
            If newWidth < newHeight Then
                newWidth = newHeight
            End If
            If newHeight < newWidth Then
                newHeight = newWidth
            End If
        End If
        Dim image_ As Image = Me.f_imageCreationUtil.createImageWH(newWidth, newHeight)
        If image_.isMutable() Then
            Dim halfWidthDelta As Integer = (newWidth - originalImage.getWidth()) \ 2
            Dim halfHeightDelta As Integer = (newHeight - originalImage.getHeight()) \ 2
            Dim graphics_ As Graphics = image_.getGraphics()
            graphics_.drawImage(originalImage, halfWidthDelta, halfHeightDelta, Me.f_anchor)
            Return image_
        Else
            Throw JR.toThrow(New JException("Not Mutable"))
        End If
        End Function
    End Class

End Namespace

