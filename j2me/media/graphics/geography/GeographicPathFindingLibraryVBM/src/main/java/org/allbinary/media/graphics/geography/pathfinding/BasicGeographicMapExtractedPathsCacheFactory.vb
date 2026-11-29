' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class BasicGeographicMapExtractedPathsCacheFactory
        Inherits BaseBasicArrayListCache
        Public f_maxConcurrentPaths As Integer
        Public f_maxPaths As Integer
        Public Shared f_instance As BasicGeographicMapExtractedPathsCacheFactory

        Shared Sub New()
            BasicGeographicMapExtractedPathsCacheFactory.f_instance = New BasicGeographicMapExtractedPathsCacheFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicGeographicMapExtractedPathsCacheFactory
        Return BasicGeographicMapExtractedPathsCacheFactory.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub init(ByVal maxConcurrentPaths As Integer, ByVal maxPaths As Integer)
        If maxConcurrentPaths <> Me.f_maxConcurrentPaths Then
            If True Then
            Dim index As Integer = maxConcurrentPaths
            Do While index >= Me.f_maxConcurrentPaths
                Me.f_list.add(New BasicArrayListS(maxPaths))
            jcontinue1:
                index -= 1
            Loop
            End If
            jbreak1:
            Me.f_maxConcurrentPaths = maxConcurrentPaths
        End If
        Me.f_maxPaths = maxPaths
        End Sub
    

        Public Overridable Overloads Function getPaths() As BasicArrayList
        If Me.f_list.size() > 0 Then
            Return CType(Me.f_list.removeAt(0), BasicArrayList)
        Else
            Return New BasicArrayListS(Me.f_maxPaths)
        End If
        End Function
    

        Public Overridable Overloads Sub release(ByVal list As BasicArrayList)
        If True Then
        Dim index As Integer = list.size() - 1
        Do While index >= 0
            BasicGeographicMapExtractedPathCacheFactory.getInstance().release(CType(list.[get](index), BasicArrayList))
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        list.clear()
        Me.f_list.add(list)
        End Sub
    End Class

End Namespace

