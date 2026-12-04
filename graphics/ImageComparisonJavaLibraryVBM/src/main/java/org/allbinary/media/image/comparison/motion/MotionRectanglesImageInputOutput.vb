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

    Public Class MotionRectanglesImageInputOutput
        Implements ImageIOInterface
        Public f_logUtil As LogUtil
        Public f_NUMBER_OF_IMAGES As Integer

        Private Sub jfields_MotionRectanglesImageInputOutput()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_NUMBER_OF_IMAGES = 1
        End Sub
    

        Public Sub New()
            Me.jfields_MotionRectanglesImageInputOutput()
        End Sub
    

        Public Overridable Overloads Sub save(ByVal frame As Object)
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim motionRectanglesResultsFrameCacheable_ As MotionRectanglesResultsFrameCacheable = CType((CType(AllMotionRectanglesResultsCacheSingleton.getInstance(), AutomaticCacheInterface)).[get](frame), MotionRectanglesResultsFrameCacheable)
        If motionRectanglesResultsFrameCacheable_ IsNot Nothing Then
            Dim motionRectangles_ As MotionRectangles = motionRectanglesResultsFrameCacheable_.getMotionRectangles()
            Me.save(motionRectangles_, frame)
            motionRectanglesResultsFrameCacheable_ = CType((CType(ConsolidatedMotionRectanglesResultsCacheSingleton.getInstance(), AutomaticCacheInterface)).[get](frame), MotionRectanglesResultsFrameCacheable)
            motionRectangles_ = motionRectanglesResultsFrameCacheable_.getMotionRectangles()
            Me.save(motionRectangles_, frame)
            motionRectanglesResultsFrameCacheable_ = CType((CType(ConstrainedMotionRectanglesResultsCacheSingleton.getInstance(), AutomaticCacheInterface)).[get](frame), MotionRectanglesResultsFrameCacheable)
            motionRectangles_ = motionRectanglesResultsFrameCacheable_.getMotionRectangles()
            Me.save(motionRectangles_, frame)
        Else
            Me.f_logUtil.putF("No Motion Rectangle Results for Frame: " & JR.str(frame), Me, commonStrings_.f_SAVE)
        End If
        End Sub
    

        Public Overridable Overloads Sub save(ByVal motionRectangles_ As MotionRectangles, ByVal frame As Object)
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim filePathStringBuffer As StringMaker = New StringMaker()
        filePathStringBuffer.append(ImageOutputData.f_SAVE_PATH)
        filePathStringBuffer.append(LongUtil.fillIn(JR.toString(frame)))
        filePathStringBuffer.append("_")
        filePathStringBuffer.append(motionRectangles_.getName())
        Dim filePathStringBuffer1 As StringMaker = New StringMaker()
        filePathStringBuffer1.append(JR.toString(filePathStringBuffer))
        filePathStringBuffer1.append("_1")
        filePathStringBuffer1.append(MediaDataFactory.getInstance().f_JPG.getExtension())
        Dim filePathStringBuffer2 As StringMaker = New StringMaker()
        filePathStringBuffer2.append(JR.toString(filePathStringBuffer))
        filePathStringBuffer2.append("_2")
        filePathStringBuffer2.append(MediaDataFactory.getInstance().f_JPG.getExtension())
        Dim filePathStringBuffer3 As StringMaker = New StringMaker()
        filePathStringBuffer3.append(JR.toString(filePathStringBuffer))
        filePathStringBuffer3.append(MediaDataFactory.getInstance().f_JPG.getExtension())
        Me.f_logUtil.putF("Motion Image File Path 1: " & JR.str(JR.toString(filePathStringBuffer1)), Me, commonStrings_.f_SAVE)
        Me.f_logUtil.putF("Motion Image File Path 2: " & JR.str(JR.toString(filePathStringBuffer2)), Me, commonStrings_.f_SAVE)
        Me.f_logUtil.putF("Motion Image File Path 2: " & JR.str(JR.toString(filePathStringBuffer3)), Me, commonStrings_.f_SAVE)
        Dim bufferedImageCacheables As BufferedImageCacheable() = New BufferedImageCacheable((Me.f_NUMBER_OF_IMAGES) - 1) {}
        Dim imageComparisonInfo As ImageComparisonResult = motionRectangles_.getImageComparisonResult()
        Dim originalBufferedImage As BufferedImage = imageComparisonInfo.getBufferedImages()(0)
        Dim bufferedImageInfo_ As BufferedImageInfo = BufferedImageInfoFactory.getInstance(imageComparisonInfo.f_imageWidth, imageComparisonInfo.f_imageHeight, originalBufferedImage.[getType]())
        Dim poolInterface_ As PoolInterface = BufferedImagePoolSingleton.getInstance()
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_NUMBER_OF_IMAGES
            bufferedImageCacheables(index) = CType(poolInterface_.remove(bufferedImageInfo_), BufferedImageCacheable)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        bufferedImageCacheables(0).getBufferedImage().setData(imageComparisonInfo.getBufferedImages()(1).getData())
        If Me.f_NUMBER_OF_IMAGES > 1 Then
            bufferedImageCacheables(1).getBufferedImage().setData(imageComparisonInfo.getBufferedImages()(1).getData())
        End If
        Dim bufferedImageGraphicsArray As Graphics() = Nothing
        bufferedImageGraphicsArray = New Graphics((Me.f_NUMBER_OF_IMAGES) - 1) {}
        If True Then
        Dim index As Integer = 0
        Do While index < Me.f_NUMBER_OF_IMAGES
            bufferedImageGraphicsArray(index) = bufferedImageCacheables(index).getBufferedImage().getGraphics()
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Dim rectangelList As BasicArrayList = motionRectangles_.getVector()
        Dim size As Integer = rectangelList.size()
        If True Then
        Dim index2 As Integer = 0
        Do While index2 < size
            Dim motionRectangle_ As MotionRectangle = CType(rectangelList.[get](index2), MotionRectangle)
            Dim rectangle_ As Rectangle = motionRectangle_.getRectangle()
            If True Then
            Dim index As Integer = 0
            Do While index < Me.f_NUMBER_OF_IMAGES
                bufferedImageGraphicsArray(index).setColor(Color.f_ORANGE)
                bufferedImageGraphicsArray(index).drawRect(rectangle_.f_x, rectangle_.f_y, rectangle_.f_width, rectangle_.f_height)
            jcontinue4:
                index += 1
            Loop
            End If
            jbreak4:
        jcontinue3:
            index2 += 1
        Loop
        End If
        jbreak3:
        Dim imagePersistanceUtil_ As ImagePersistanceUtil = ImagePersistanceUtil.getInstance()
        If Me.f_NUMBER_OF_IMAGES > 1 Then
            imagePersistanceUtil_.saveWithImageIO(JR.toString(filePathStringBuffer1), bufferedImageCacheables(1).getBufferedImage())
        End If
        imagePersistanceUtil_.saveWithImageIO(JR.toString(filePathStringBuffer2), bufferedImageCacheables(0).getBufferedImage())
        If Me.f_NUMBER_OF_IMAGES > 2 Then
            imagePersistanceUtil_.saveWithImageIO(JR.toString(filePathStringBuffer3), bufferedImageCacheables(2).getBufferedImage())
        End If
        End Sub

        Private Sub jimpl_ImageIOInterface_save_1(ByVal jp0 As Object) Implements ImageIOInterface.save
            Me.save(jp0)
        End Sub
    End Class

End Namespace

