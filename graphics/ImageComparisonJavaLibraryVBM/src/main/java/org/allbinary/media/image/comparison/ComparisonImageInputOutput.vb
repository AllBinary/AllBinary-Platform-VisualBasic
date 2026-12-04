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

    Public Class ComparisonImageInputOutput
        Implements ImageIOInterface
        Public f_logUtil As LogUtil
        Public Const f_ROOT_NAME As String = "_Changed_"

        Private Sub jfields_ComparisonImageInputOutput()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_ComparisonImageInputOutput()
        End Sub
    

        Public Overridable Overloads Sub save(ByVal frame As Object)
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        If frame > 0 Then
            Dim imageComparisonResultFrameCacheable_ As ImageComparisonResultFrameCacheable = CType((CType(ImageComparisonResultCacheSingleton.getInstance(), AutomaticCacheInterface)).[get](frame), ImageComparisonResultFrameCacheable)
            If imageComparisonResultFrameCacheable_ IsNot Nothing Then
                Dim imageComparisonResult_ As ImageComparisonResult = imageComparisonResultFrameCacheable_.getImageComparisonResult()
                Me.save(imageComparisonResult_, imageComparisonResultFrameCacheable_.getFrame())
            Else
                Me.f_logUtil.putF("Comparison Results Not Available for Output: " & JR.str(frame), Me, commonStrings_.f_SAVE)
            End If
        Else
            Me.f_logUtil.putF("No Comparison Results: for first frame: " & JR.str(frame), Me, commonStrings_.f_SAVE)
        End If
        End Sub
    

        Public Overridable Overloads Sub save(ByVal imageComparisonResult_ As ImageComparisonResult, ByVal frame As Object)
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim filePathStringBuffer As StringMaker = New StringMaker()
        filePathStringBuffer.append(ImageOutputData.f_SAVE_PATH)
        filePathStringBuffer.append(LongUtil.fillIn(JR.toString(frame)))
        filePathStringBuffer.append(ComparisonImageInputOutput.f_ROOT_NAME)
        Dim filePathStringBuffer1 As StringMaker = New StringMaker()
        filePathStringBuffer1.append(JR.toString(filePathStringBuffer))
        filePathStringBuffer1.append("_1")
        filePathStringBuffer1.append(MediaDataFactory.getInstance().f_JPG.getExtension())
        Dim filePath1 As String = JR.toString(filePathStringBuffer1)
        Dim filePathStringBuffer2 As StringMaker = New StringMaker()
        filePathStringBuffer2.append(JR.toString(filePathStringBuffer))
        filePathStringBuffer2.append("_2")
        filePathStringBuffer2.append(MediaDataFactory.getInstance().f_JPG.getExtension())
        Dim filePath2 As String = JR.toString(filePathStringBuffer2)
        Dim bufferedImageCacheables As BufferedImageCacheable() = ChangedPixelsUtil.generateBufferedImageChacheables(imageComparisonResult_)
        Me.f_logUtil.putF("Comparison Image File Path 1: " & JR.str(filePath1), Me, commonStrings_.f_SAVE)
        Me.f_logUtil.putF("Comparison Image File Path 2: " & JR.str(filePath2), Me, commonStrings_.f_SAVE)
        Dim bufferedImageArray As BufferedImage() = New BufferedImage((2) - 1) {}
        bufferedImageArray(0) = bufferedImageCacheables(0).getBufferedImage()
        bufferedImageArray(1) = bufferedImageCacheables(1).getBufferedImage()
        Dim imagePersistanceUtil_ As ImagePersistanceUtil = ImagePersistanceUtil.getInstance()
        imagePersistanceUtil_.saveWithImageIO(filePath1, bufferedImageArray(0))
        imagePersistanceUtil_.saveWithImageIO(filePath2, bufferedImageArray(1))
        End Sub

        Private Sub jimpl_ImageIOInterface_save_1(ByVal jp0 As Object) Implements ImageIOInterface.save
            Me.save(jp0)
        End Sub
    End Class

End Namespace

