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

    Public Class ImageCache
        Inherits ImageCacheBase
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_systemWrapper As ABSystemWrapper
        Public f_tsUtil As TsUtil
        Public Shared f_NULL_IMAGE_CACHE As ImageCache

        Shared Sub New()
            ImageCache.f_NULL_IMAGE_CACHE = New ImageCache()
        End Sub

        Private Sub jfields_ImageCache()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_systemWrapper = ABSystemWrapper.getInstance()
            Me.f_tsUtil = TsUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_ImageCache()
        End Sub
    

        Public Overloads Overrides Function [get](ByVal caller As String, ByVal width As Integer, ByVal height As Integer) As Image
        Dim foundIndex As Integer = Me.getIndexWH(width, height)
        Dim image As Image = Me.getFromAvailable(foundIndex, width, height)
        If JR.same(image, NullImage.f_NULL_IMAGE) Then
            Me.f_volume = Me.f_volume + (width * height)
            If Me.f_volume > 32000 Then
                Me.f_tsUtil.gc()
                Me.f_volume = 0
            End If
            image = Me.createImage(caller, width, height)
            If foundIndex = (-1) Then
                foundIndex = Me.f_nextIndex
                Me.f_widths(Me.f_nextIndex) = width
                Me.f_heights(Me.f_nextIndex) = height
                Me.f_nextIndex += 1
            End If
            Me.f_listOfList(foundIndex).add(image)
        End If
        Return image
        End Function
    

        Public Overridable Overloads Function [get](ByVal key As Object) As Image
        Dim resourceUtil As ResourceUtil = ResourceUtil.getInstance()
        Dim resourceId As Object = resourceUtil.getResourceId(CType(key, String))
        Dim image As Image = Me.getImage(resourceId)
        If JR.same(image, NullImage.f_NULL_IMAGE) Then
            Dim inputStream As InputStream = Nothing
            Try
                Me.f_logUtil.putF(Memory.getInfo(), Me, Me.f_commonStrings.f_GET)
                image = Me.createImage(key, inputStream)
            Catch jex1 As System.Exception
                Dim jt1 As Object = JR.throwable(jex1)
                If TypeOf jt1 Is JException Then
                    Dim e As JException = jt1
                Me.f_logUtil.put("Exception: Trying Again After GC", Me, Me.f_commonStrings.f_GET, e)
                Me.f_logUtil.putF(JR.toString(New StringMaker().append("InputStream: ").append(JR.toString(inputStream))), Me, Me.f_commonStrings.f_GET)
                Me.f_tsUtil.gc()
                Me.f_tsUtil.gc()
                Me.f_logUtil.putF(Memory.getInfo(), Me, Me.f_commonStrings.f_GET)
                Thread.sleep(100)
                image = Me.createImage(key, inputStream)
                Else
                    Throw
                End If
            End Try
            Me.f_hashtable.put(resourceId, image)
        End If
        Return image
        End Function
    

        Public Overridable Overloads Function getIndex(ByVal key As Object) As Integer
        Dim gdResources As GDResources = GDResources.getInstance()
        Dim resourceStringArray As String() = gdResources.f_resourceStringArray
        Dim size As Integer = resourceStringArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            If JR.same(resourceStringArray(index), key) Then
                Return index
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("unable to find key: ").append(StringUtil.getInstance().toString(key))), Me, Me.f_commonStrings.f_RUN)
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function createImage(ByVal key As Object, ByVal inputStream As InputStream) As Image
        Return Image.createImageLater(CType(key, String), -1, -1)
        End Function
    

        Public Overridable Overloads Function isLazy() As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    End Class

End Namespace

