' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class SimpleFileUtil
        Public f_logUtil As LogUtil
        Public f_NULL_WRITER As Writer
        Public f_NULL_READER As Reader
        Public f_commonStrings As CommonStrings
        Public f_nullUtil As NullUtil
        Public f_streamUtil As StreamUtil
        Public Shared f_instance As SimpleFileUtil

        Shared Sub New()
            SimpleFileUtil.f_instance = New SimpleFileUtil()
        End Sub

        Public Sub New()
            Me.jfields_SimpleFileUtil()
        End Sub

        Private Sub jfields_SimpleFileUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_NULL_WRITER = SimpleFileUtil.nullWriter()
            Me.f_NULL_READER = SimpleFileUtil.nullReader()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_nullUtil = NullUtil.getInstance()
            Me.f_streamUtil = StreamUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As SimpleFileUtil
        Return SimpleFileUtil.f_instance
        End Function
    

        Public Shared Overloads Function nullOutputStream() As OutputStream
        Return Global.AllBinary.NullOutputStream.f_NULL_OUTPUT_STREAM
        End Function
    

        Public Shared Overloads Function nullWriter() As Writer
        Return Global.AllBinary.NullWriter.f_NULL_WRITER
        End Function
    

        Public Shared Overloads Function nullReader() As Reader
        Return Global.AllBinary.NullReader.f_NULL_READER
        End Function
    

        Public Overridable Overloads Function loadFileAsList(ByVal inputStream_ As InputStream, ByVal max As Integer, ByVal byteArray1 As SByte()) As BasicArrayList
        Return Me.loadFileAsListReturnLine(inputStream_, max, byteArray1, 0)
        End Function
    

        Public Overridable Overloads Function loadFileAsListReturnLine(ByVal inputStream_ As InputStream, ByVal max As Integer, ByVal byteArray1 As SByte(), ByVal includeReturnLine As Integer) As BasicArrayList
        Dim stringList As BasicArrayList = New BasicArrayListD()
        If inputStream_ Is Nothing Then
            Return stringList
        End If
        Dim byteArray As SByte() = Me.f_nullUtil.f_NULL_BYTE_ARRAY
        Try
            Dim outputStream2_ As ByteArrayOutputStream = New ByteArrayOutputStream(max)
            byteArray = Me.f_streamUtil.getByteArray(inputStream_, outputStream2_, byteArray1)
            Me.f_streamUtil.close(inputStream_)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_streamUtil.close(inputStream_)
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_ADD, e)
            Else
                Throw
            End If
        End Try
        If byteArray Is Nothing Then
            Return stringList
        End If
        Dim size As Integer = byteArray.Length
        Dim index As Integer = 0
        Dim startIndex As Integer = 0
        Dim returnLine As Integer = 0
        Do While index < size
            startIndex = index
            Do While (index < (size - 1)) AndAlso (byteArray(index) <> (CSByte(AscW(ChrW(10)))))
                index += 1
            jcontinue2:
            Loop
            jbreak2:
            If includeReturnLine = 0 Then
                If (index > 0) AndAlso (byteArray(index - 1) = (CSByte(AscW(ChrW(13))))) Then
                    returnLine = 1
                Else
                    returnLine = 0
                End If
            End If
            Dim s As String = JString.newString(byteArray, startIndex, (((index + includeReturnLine) - returnLine) - startIndex))
            stringList.add(s)
            index += 1
        jcontinue1:
        Loop
        jbreak1:
        Return stringList
        End Function
    

        Public Overridable Overloads Function createStringFromArrayOfStrings(ByVal stringArray As String()) As String
        Dim stringMaker_ As StringMaker = New StringMaker()
        Dim size As Integer = stringArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            stringMaker_.append(stringArray(index))
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return JR.toString(stringMaker_)
        End Function
    End Class

End Namespace

