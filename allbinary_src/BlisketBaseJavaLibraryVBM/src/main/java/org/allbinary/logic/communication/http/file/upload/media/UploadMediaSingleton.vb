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

    Public Class UploadMediaSingleton
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_readerFileTypesHashMap As HashMap
        Public f_writerFileTypesHashMap As HashMap
        Public Shared f_uploadMedia As UploadMediaSingleton

        Private Sub jfields_UploadMediaSingleton()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_UploadMediaSingleton()
        Me.f_readerFileTypesHashMap = StdUtil.getInstance().createHashMap()
        Me.f_writerFileTypesHashMap = StdUtil.getInstance().createHashMap()
        Dim hashMap As HashMap = MediaData.toHashMap()
        Dim [set] As [Set] = hashMap.keySet()
        Dim mediaDataNameArray As Object() = [set].toArray()
        Dim size As Integer = mediaDataNameArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim mediaDataName As String = CType(mediaDataNameArray(index), String)
            Dim mediaData_ As MediaData = CType(hashMap.[get](mediaDataName), MediaData)
            Me.f_readerFileTypesHashMap.put(mediaData_.getName(), mediaData_.[getType]())
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Dim mediaIOUtil_ As MediaIOUtil = MediaIOUtil.getInstance()
        Dim RESIZABLE_MEDIA As String = MediaTypeData.getInstance().f_RESIZABLE_MEDIA
        Dim readerFileTypes As String() = mediaIOUtil_.getReaderFormatNames()
        If True Then
        Dim index As Integer = 0
        Do While index < readerFileTypes.Length
            Me.f_readerFileTypesHashMap.put(readerFileTypes(index), RESIZABLE_MEDIA)
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Dim writerFileTypes As String() = mediaIOUtil_.getWriterFormatNames()
        If True Then
        Dim index As Integer = 0
        Do While index < writerFileTypes.Length
            Me.f_writerFileTypesHashMap.put(writerFileTypes(index), RESIZABLE_MEDIA)
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Supported Media Readers: ")
            stringBuffer.append(JR.toString(Me.f_readerFileTypesHashMap))
            stringBuffer.append(" Writers: ")
            stringBuffer.append(JR.toString(Me.f_writerFileTypesHashMap))
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        End Sub
    

        Public Shared Overloads Function getInstance() As UploadMediaSingleton
        If UploadMediaSingleton.f_uploadMedia Is Nothing Then
            UploadMediaSingleton.f_uploadMedia = New UploadMediaSingleton()
        End If
        Return UploadMediaSingleton.f_uploadMedia
        End Function
    

        Public Overridable Overloads Function isReaderSupported(ByVal mediaFileType As String) As Boolean
        Return Me.f_readerFileTypesHashMap.containsKey(mediaFileType)
        End Function
    

        Public Overridable Overloads Function isWriterSupported(ByVal mediaFileType As String) As Boolean
        Return Me.f_readerFileTypesHashMap.containsKey(mediaFileType)
        End Function
    

        Public Overridable Overloads Function isSupported(ByVal mediaFileType As String) As Boolean
        Return Me.isReaderSupported(mediaFileType) AndAlso Me.isWriterSupported(mediaFileType)
        End Function
    

        Public Overridable Overloads Function isMedia(ByVal mediaFileType As String, ByVal aMediaType As String) As Boolean
        Return Me.isReaderMedia(mediaFileType, aMediaType) AndAlso Me.isWriterMedia(mediaFileType, aMediaType)
        End Function
    

        Public Overridable Overloads Function isReaderMedia(ByVal mediaFileType As String, ByVal aMediaType As String) As Boolean
        Return Me.isMedia(mediaFileType, aMediaType, Me.f_readerFileTypesHashMap)
        End Function
    

        Public Overridable Overloads Function isWriterMedia(ByVal mediaFileType As String, ByVal aMediaType As String) As Boolean
        Return Me.isMedia(mediaFileType, aMediaType, Me.f_writerFileTypesHashMap)
        End Function
    

        Public Overloads Function isMedia(ByVal mediaFileType As String, ByVal aMediaType As String, ByVal hashMap As HashMap) As Boolean
        If hashMap.containsKey(mediaFileType) Then
            Dim mediaType As String = CType(hashMap.[get](mediaFileType), String)
            If JString.compareTo(mediaType, aMediaType) = 0 Then
                Return True
            Else
                Return False
            End If
        Else
            Return False
        End If
        End Function
    End Class

End Namespace

