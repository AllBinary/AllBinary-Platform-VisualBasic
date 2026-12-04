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

    Public Class InventoryUploadMediaUtil
        Public f_logUtil As LogUtil
        Public f_mediaUtil As MediaUtil
        Public f_LARGEWIDTH As Integer
        Public f_LARGEHEIGHT As Integer
        Public f_MEDIUMWIDTH As Integer
        Public f_MEDIUMHEIGHT As Integer
        Public f_SMALLWIDTH As Integer
        Public f_SMALLHEIGHT As Integer
        Public f_SMALL As String
        Public f_MEDIUM As String
        Public f_LARGE As String
        Public f_storeFrontInterface As StoreFrontInterface
        Public f_itemInterface As ItemInterface

        Private Sub jfields_InventoryUploadMediaUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_mediaUtil = MediaUtil.getInstance()
            Me.f_LARGEWIDTH = 1024
            Me.f_LARGEHEIGHT = 1024
            Me.f_MEDIUMWIDTH = 256
            Me.f_MEDIUMHEIGHT = 256
            Me.f_SMALLWIDTH = 128
            Me.f_SMALLHEIGHT = 128
            Me.f_SMALL = "Small"
            Me.f_MEDIUM = "Medium"
            Me.f_LARGE = "Large"
        End Sub
    

        Public Sub New(ByVal storeFrontInterface_ As StoreFrontInterface, ByVal itemInterface_ As ItemInterface)
            Me.jfields_InventoryUploadMediaUtil()
        Me.f_storeFrontInterface = storeFrontInterface_
        Me.f_itemInterface = itemInterface_
        End Sub
    

        Public Overridable Overloads Function saveFiles(ByVal byteArray As SByte(), ByVal fileName As String, ByVal mediaData_ As MediaData) As ItemInterface
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
            Me.f_logUtil.putF("Start FileName: " & JR.str(fileName), Me, "saveFiles()")
        End If
        If StringValidationUtil.getInstance().isEmpty(fileName) Then
            Throw JR.toThrow(New JException("Image File Name Was Null"))
        End If
        Dim fileUtil_ As FileUtil = FileUtil.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(URLGLOBALS.getWebappPath())
        stringBuffer.append(Me.f_storeFrontInterface.getCurrentHostNamePath())
        stringBuffer.append(Me.f_itemInterface.getCategory())
        Dim fullPath As String = JR.toString(stringBuffer)
        Dim imageDirectoryFile As AbFile = AbFile.createAbFile(fullPath)
        If Not (imageDirectoryFile.isDirectory()) Then
            Throw JR.toThrow(New JException("Unable to save file to non existant directory"))
        End If
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append(fullPath)
        stringBuffer.append(fileName)
        stringBuffer.append(AbPathData.getInstance().f_EXTENSION_SEP)
        stringBuffer.append(mediaData_.getName())
        Dim originalImageFile As AbFile = AbFile.createAbFile(JR.toString(stringBuffer))
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
            Me.f_logUtil.putF("Saving Original Image: " & JR.str(originalImageFile), Me, "saveFiles()")
        End If
        originalImageFile.createNewFile()
        fileUtil_.write(New ByteArrayInputStream(byteArray), originalImageFile)
        Dim uploadMedia As UploadMediaSingleton = UploadMediaSingleton.getInstance()
        Dim isMediaSupported As Boolean = uploadMedia.isWriterSupported(mediaData_.getName()) OrElse uploadMedia.isReaderSupported(mediaData_.getName())
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
            stringBuffer.delete(0, stringBuffer.length())
            stringBuffer.append("Is Image Type: ")
            stringBuffer.append(mediaData_.getName())
            stringBuffer.append(" supported: ")
            stringBuffer.appendboolean(isMediaSupported)
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "saveFiles()")
        End If
        Dim defaultMediaData As MediaData = MediaData.getDefault()
        Me.setFileNames(fileName)
        If isMediaSupported Then
            Dim isMediaResizable As Boolean = uploadMedia.isWriterMedia(mediaData_.getName(), MediaTypeData.getInstance().f_RESIZABLE_MEDIA)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
                stringBuffer.delete(0, stringBuffer.length())
                stringBuffer.append("Is ")
                stringBuffer.append(JR.toString(mediaData_))
                stringBuffer.append(" Image Resize Supported:")
                stringBuffer.appendboolean(uploadMedia.isSupported(mediaData_.getName()))
                stringBuffer.append(" WriterMedia: ")
                stringBuffer.appendboolean(isMediaResizable)
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "saveFiles()")
            End If
            If isMediaResizable Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
                    Me.f_logUtil.putF("Saving Small Image: " & JR.str(Me.f_itemInterface.getSmallImage()), Me, "saveFiles()")
                End If
                Me.f_mediaUtil.saveImageFile(originalImageFile, Me.f_itemInterface.getSmallImage(), fullPath, mediaData_, Me.f_SMALLWIDTH, Me.f_SMALLHEIGHT)
                Me.f_mediaUtil.saveImageFile(originalImageFile, Me.f_itemInterface.getMediumImage(), fullPath, mediaData_, Me.f_MEDIUMWIDTH, Me.f_MEDIUMHEIGHT)
                Me.f_mediaUtil.saveImageFile(originalImageFile, Me.f_itemInterface.getLargeImage(), fullPath, mediaData_, Me.f_LARGEWIDTH, Me.f_LARGEHEIGHT)
            Else
                Dim isConvertable As Boolean = mediaData_.isConvertableTo(defaultMediaData)
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
                    stringBuffer.delete(0, stringBuffer.length())
                    stringBuffer.append("Converting: ")
                    stringBuffer.append(defaultMediaData.getName())
                    stringBuffer.append(" into ")
                    stringBuffer.append(mediaData_.getName())
                    stringBuffer.append(" if Convertable is it: ")
                    stringBuffer.appendboolean(isConvertable)
                    Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "saveFiles()")
                End If
                If isConvertable Then
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
                        Me.f_logUtil.putF("Saving Small Image: " & JR.str(Me.f_itemInterface.getSmallImage()), Me, "saveFiles()")
                    End If
                    Me.f_mediaUtil.saveImageFile(originalImageFile, Me.f_itemInterface.getSmallImage(), fullPath, defaultMediaData, Me.f_SMALLWIDTH, Me.f_SMALLHEIGHT)
                    Me.f_mediaUtil.saveImageFile(originalImageFile, Me.f_itemInterface.getMediumImage(), fullPath, defaultMediaData, Me.f_MEDIUMWIDTH, Me.f_MEDIUMHEIGHT)
                    Me.f_mediaUtil.saveImageFile(originalImageFile, Me.f_itemInterface.getLargeImage(), fullPath, defaultMediaData, Me.f_LARGEWIDTH, Me.f_LARGEHEIGHT)
                Else
                    Dim smallImageFile As AbFile = AbFile.createAbFile(Me.f_itemInterface.getSmallImage())
                    smallImageFile.createNewFile()
                    fileUtil_.write(New ByteArrayInputStream(byteArray), smallImageFile)
                    Dim mediumImageFile As AbFile = AbFile.createAbFile(Me.f_itemInterface.getMediumImage())
                    smallImageFile.createNewFile()
                    fileUtil_.write(New ByteArrayInputStream(byteArray), mediumImageFile)
                    Dim largeImageFile As AbFile = AbFile.createAbFile(Me.f_itemInterface.getSmallImage())
                    largeImageFile.createNewFile()
                    fileUtil_.write(New ByteArrayInputStream(byteArray), largeImageFile)
                End If
            End If
        End If
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_CATEGORY) Then
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.putF(commonStrings_.f_END, Me, "saveFiles()")
        End If
        Return Me.f_itemInterface
        End Function
    

        Public Overloads Sub setFileNames(ByVal fileName As String)
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_itemInterface.getId())
        stringBuffer.append(AbPathData.getInstance().f_EXTENSION_SEP)
        stringBuffer.append(MediaData.getDefault().getName())
        Dim [END] As String = JR.toString(stringBuffer)
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append(fileName)
        stringBuffer.append(Me.f_SMALL)
        stringBuffer.append([END])
        Dim newImageFileName As String = JR.toString(stringBuffer)
        Me.f_itemInterface.setSmallImage(newImageFileName)
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append(fileName)
        stringBuffer.append(Me.f_MEDIUM)
        stringBuffer.append([END])
        newImageFileName = JR.toString(stringBuffer)
        Me.f_itemInterface.setMediumImage(newImageFileName)
        stringBuffer.delete(0, stringBuffer.length())
        stringBuffer.append(fileName)
        stringBuffer.append(Me.f_LARGE)
        stringBuffer.append([END])
        newImageFileName = JR.toString(stringBuffer)
        Me.f_itemInterface.setLargeImage(newImageFileName)
        End Sub
    End Class

End Namespace

