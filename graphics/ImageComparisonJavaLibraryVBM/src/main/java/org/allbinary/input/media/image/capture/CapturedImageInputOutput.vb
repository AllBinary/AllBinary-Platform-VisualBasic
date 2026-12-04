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

    Public Class CapturedImageInputOutput
        Implements ImageIOInterface
        Public f_logUtil As LogUtil

        Public Sub New()
            Me.jfields_CapturedImageInputOutput()
        End Sub

        Private Sub jfields_CapturedImageInputOutput()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Overridable Overloads Sub save(ByVal frame As Object)
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim capturedBufferedImageCacheable As BufferedImageFrameCacheable = (CType((CType(CapturedBufferedImagesCacheSingleton.getInstance(), AutomaticCacheInterface)).[get](frame), BufferedImageFrameCacheable))
        Me.f_logUtil.putF(("Saving: " & JR.str(JR.toString(capturedBufferedImageCacheable))), Me, commonStrings_.f_SAVE)
        Me.save(capturedBufferedImageCacheable.getBufferedImage(), frame)
        End Sub
    

        Public Overridable Overloads Sub save(ByVal bufferedImage As BufferedImage, ByVal frame As Object)
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Dim imageUtil_ As ImageUtil = ImageUtil.getInstance()
        Dim filePathStringBuffer As StringMaker = New StringMaker()
        filePathStringBuffer.append(ImageOutputData.f_SAVE_PATH)
        filePathStringBuffer.append(LongUtil.fillIn(JR.toString(frame)))
        filePathStringBuffer.append(MediaDataFactory.getInstance().f_JPG.getExtension())
        Dim filePath As String = JR.toString(filePathStringBuffer)
        Me.f_logUtil.putF(("Image File Path: " & JR.str(filePath) & JR.str(imageUtil_.toString(bufferedImage))), Me, commonStrings_.f_SAVE)
        Dim imagePersistanceUtil_ As ImagePersistanceUtil = ImagePersistanceUtil.getInstance()
        imagePersistanceUtil_.saveWithImageIO(filePath, bufferedImage)
        End Sub

        Private Sub jimpl_ImageIOInterface_save_1(ByVal jp0 As Object) Implements ImageIOInterface.save
            Me.save(jp0)
        End Sub
    End Class

End Namespace

