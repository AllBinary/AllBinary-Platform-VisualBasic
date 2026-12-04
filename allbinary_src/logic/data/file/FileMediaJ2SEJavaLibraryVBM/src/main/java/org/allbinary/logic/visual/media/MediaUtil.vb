' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class MediaUtil
        Public f_logUtil As LogUtil
        Public Shared f_instance As MediaUtil

        Shared Sub New()
            MediaUtil.f_instance = New MediaUtil()
        End Sub

        Private Sub jfields_MediaUtil()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As MediaUtil
        Return MediaUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_MediaUtil()
        End Sub
    

        Public Overridable Overloads Sub saveImageFile(ByVal originalImageFile As AbFile, ByVal newImageFileName As String, ByVal category As String, ByVal mediaData_ As MediaData, ByVal newWidth As Integer, ByVal newHeight As Integer)
        If (originalImageFile Is Nothing) OrElse (Not (originalImageFile.isFile())) Then
            Throw JR.toThrow(New JException("Original Image File Does Not Exist."))
        End If
        Dim bufferedImage As BufferedImage = ImageIOUtil.read(originalImageFile)
        If bufferedImage Is Nothing Then
            Throw JR.toThrow(New JException("Unable to find ImageReader for this file."))
        End If
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Dim hashMap As HashMap = Me.getImageBufferPropertyHashMap(bufferedImage)
            Me.f_logUtil.putF("Image Properties: " & JR.str(JR.toString(hashMap)), Me, "saveImageFile()")
        End If
        Dim imageFile As AbFile = AbFile.createAbFile(JR.str(category) & JR.str(newImageFileName))
        imageFile.createNewFile()
        Dim imageUtil_ As ImageUtil = ImageUtil.getInstance()
        Dim newBufferedImage As BufferedImage = imageUtil_.createBufferedImageForSave(bufferedImage, newWidth, newHeight)
        Dim isWritten As Boolean = ImageIOUtil.write(CType(newBufferedImage, RenderedImage), mediaData_.getName(), imageFile)
        If Not (isWritten) Then
            Throw JR.toThrow(New JException("Unable to write."))
        End If
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
            Dim commonLabels_ As CommonLabels = CommonLabels.getInstance()
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Get Path: ")
            stringBuffer.append(originalImageFile.getPath())
            stringBuffer.append(("" & ChrW(10) & "NewImageFileName: "))
            stringBuffer.append(newImageFileName)
            stringBuffer.append(("" & ChrW(10) & "Category: "))
            stringBuffer.append(category)
            stringBuffer.append(("" & ChrW(10) & "Save File Type: "))
            stringBuffer.append(mediaData_.getName())
            stringBuffer.append(("" & ChrW(10) & "New")).append(commonLabels_.f_WIDTH_LABEL)
            stringBuffer.appendint(newWidth)
            stringBuffer.append(("" & ChrW(10) & "New")).append(commonLabels_.f_HEIGHT_LABEL)
            stringBuffer.appendint(newHeight)
            stringBuffer.append(("" & ChrW(10) & "File Length: "))
            stringBuffer.appendlong(originalImageFile.length())
            stringBuffer.append(("" & ChrW(10) & "New File Length: "))
            stringBuffer.appendlong(imageFile.length())
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "saveImageFile()")
        End If
        End Sub
    

        Public Shared Overloads Function getImageBufferPropertyHashMap(ByVal bufferedImage As BufferedImage) As HashMap
        Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
        Dim propertyStringArray As String() = bufferedImage.getPropertyNames()
        If propertyStringArray IsNot Nothing Then
            If True Then
            Dim index As Integer = 0
            Do While index < propertyStringArray.Length
                Dim propertyObject As Object = bufferedImage.getProperty(propertyStringArray(index))
                hashMap.put(propertyStringArray(index), JR.toString(propertyObject))
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        End If
        Return hashMap
        End Function
    End Class

End Namespace

