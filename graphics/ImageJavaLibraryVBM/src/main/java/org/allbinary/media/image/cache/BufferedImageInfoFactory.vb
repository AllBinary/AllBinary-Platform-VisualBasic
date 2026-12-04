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

    Public Class BufferedImageInfoFactory
        Public Shared f_hashMap As HashMap

        Shared Sub New()
            BufferedImageInfoFactory.f_hashMap = StdUtil.getInstance().createHashMap()
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal width As Integer, ByVal height As Integer, ByVal type As Integer) As BufferedImageInfo
        Dim stringbuffer As StringMaker = New StringMaker()
        stringbuffer.appendint(width)
        stringbuffer.appendint(height)
        stringbuffer.appendint(type)
        Dim key As String = JR.toString(stringbuffer)
        Dim bufferedImageInfo_ As BufferedImageInfo = CType(BufferedImageInfoFactory.f_hashMap.[get](key), BufferedImageInfo)
        If bufferedImageInfo_ Is Nothing Then
            bufferedImageInfo_ = New BufferedImageInfo(width, height, type)
            BufferedImageInfoFactory.f_hashMap.put(key, bufferedImageInfo_)
        End If
        Return bufferedImageInfo_
        End Function
    End Class

End Namespace

