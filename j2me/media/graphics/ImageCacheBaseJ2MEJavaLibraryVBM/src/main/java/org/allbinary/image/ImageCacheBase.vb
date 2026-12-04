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

    Public Class ImageCacheBase
        Public f_logUtil As LogUtil
        Public f_imageFactory As ImageFactory
        Public f_hashtable As ABHashtable
        Public f_SIZE As Integer
        Public f_widths As Integer()
        Public f_heights As Integer()
        Public f_listOfList As BasicArrayList()
        Public f_availableListOfList As BasicArrayList()
        Public f_volume As Integer
        Public f_nextIndex As Integer

        Private Sub jfields_ImageCacheBase()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_imageFactory = ImageFactory.getInstance()
            Me.f_hashtable = StdUtil.getInstance().createHashtable()
            Me.f_SIZE = 128
            Me.f_widths = New Integer((Me.f_SIZE) - 1) {}
            Me.f_heights = New Integer((Me.f_SIZE) - 1) {}
            Me.f_listOfList = New BasicArrayList((Me.f_SIZE) - 1) {}
            Me.f_availableListOfList = New BasicArrayList((Me.f_SIZE) - 1) {}
            Me.f_volume = 0
            Me.f_nextIndex = 0
        End Sub
    

        Public Sub New()
            Me.jfields_ImageCacheBase()
        If True Then
        Dim index As Integer = Me.f_listOfList.Length - 1
        Do While index >= 0
            Me.f_listOfList(index) = New BasicArrayListD()
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        If True Then
        Dim index As Integer = Me.f_availableListOfList.Length - 1
        Do While index >= 0
            Me.f_availableListOfList(index) = New BasicArrayListD()
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overridable Overloads Function getImage(ByVal resourceId As Object) As Image
        Dim imageCanBeNull As Object = Me.f_hashtable.[get](resourceId)
        If imageCanBeNull Is Nothing Then
            Return NullImage.f_NULL_IMAGE
        End If
        Return CType(imageCanBeNull, Image)
        End Function
    

        Public Overridable Overloads Sub releaseAll()
        If True Then
        Dim index As Integer = Me.f_listOfList.Length - 1
        Do While index >= 0
            Me.f_availableListOfList(index).clear()
            Me.f_availableListOfList(index).addAllList(Me.f_listOfList(index))
        jcontinue3:
            index -= 1
        Loop
        End If
        jbreak3:
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("ImageCache: ").append(JR.toString(Me))), Me, "releaseAll")
        End Sub
    

        Public Overridable Overloads Function getIndexWH(ByVal width As Integer, ByVal height As Integer) As Integer
        Dim foundIndex As Integer = -1
        Dim size_ As Integer = Me.f_widths.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size_
            If (Me.f_widths(index) = width) AndAlso (Me.f_heights(index) = height) Then
                foundIndex = index
                Return foundIndex
            End If
        jcontinue4:
            index += 1
        Loop
        End If
        jbreak4:
        Return foundIndex
        End Function
    

        Public Overridable Overloads Function getFromAvailable(ByVal foundIndex As Integer, ByVal width As Integer, ByVal height As Integer) As Image
        If foundIndex <> (-1) Then
            If Me.f_availableListOfList(foundIndex).size() > 0 Then
                Dim list As BasicArrayList = Me.f_availableListOfList(foundIndex)
                Return CType(list.removeAt(list.size() - 1), Image)
            End If
        End If
        Return NullImage.f_NULL_IMAGE
        End Function
    

        Public Overridable Overloads Function [get](ByVal caller As String, ByVal width As Integer, ByVal height As Integer) As Image
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getWithKey(ByVal key As Object) As Image
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function createImage(ByVal caller As String, ByVal width As Integer, ByVal height As Integer) As Image
        Return Me.f_imageFactory.createImage(caller, width, height)
        End Function
    

        Public Overridable Overloads Function createImageFromInputStream(ByVal key As Object, ByVal inputStream_ As InputStream) As Image
        Return Me.f_imageFactory.createImageFromInputStream(key, inputStream_)
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        If True Then
        Dim index As Integer = Me.f_nextIndex - 1
        Do While index >= 0
            Dim width As Integer = Me.f_widths(index)
            Dim height As Integer = Me.f_heights(index)
            Dim total As Integer = Me.f_listOfList(index).size()
            Dim totalAvailable As Integer = Me.f_availableListOfList(index).size()
            stringBuffer.append(" w: ")
            stringBuffer.appendint(width)
            stringBuffer.append(" h: ")
            stringBuffer.appendint(height)
            stringBuffer.append(CommonSeps.getInstance().f_SPACE)
            stringBuffer.append(CommonLabels.getInstance().f_TOTAL_LABEL)
            stringBuffer.appendint(total)
            stringBuffer.append(" available: ")
            stringBuffer.appendint(totalAvailable)
        jcontinue5:
            index -= 1
        Loop
        End If
        jbreak5:
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Function getHashtableP() As ABHashtable
        Return Me.f_hashtable
        End Function
    

        Public Overridable Overloads Sub init(ByVal image_ As Image)
        End Sub
    

        Public Overridable Overloads Sub initProgress()
        End Sub
    End Class

End Namespace

