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

    Public Class PathCacheFactory
        Public f_basicArrayListUtil As BasicArrayListUtil
        Public f_hashtable As ABHashtable
        Public Shared f_pathFactory As PathCacheFactory

        Shared Sub New()
            PathCacheFactory.f_pathFactory = New PathCacheFactory()
        End Sub

        Private Sub jfields_PathCacheFactory()
            Me.f_basicArrayListUtil = BasicArrayListUtil.getInstance()
            Me.f_hashtable = StdUtil.getInstance().createHashtable()
        End Sub
    

        Public Sub New()
            Me.jfields_PathCacheFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As PathCacheFactory
        Return PathCacheFactory.f_pathFactory
        End Function
    

        Public Overridable Overloads Function getSize() As Integer
        Return Me.f_hashtable.size()
        End Function
    

        Public Overridable Overloads Sub add(ByVal pathId As Object, ByVal list As BasicArrayList)
        Me.f_hashtable.put(pathId, list)
        End Sub
    

        Public Overridable Overloads Sub remove(ByVal pathId As Object)
        Me.f_hashtable.remove(pathId)
        End Sub
    

        Public Overridable Overloads Sub removeAll()
        Me.f_hashtable.clear()
        If Me.f_hashtable.size() > 0 Then
            Throw JR.toThrow(New JException("Did not clear"))
        End If
        End Sub
    

        Public Overridable Overloads Function getOrCreate(ByVal pathIdInteger As Object) As BasicArrayList
        Dim listCanBeNull As Object = Me.f_hashtable.[get](pathIdInteger)
        If listCanBeNull Is Nothing Then
            listCanBeNull = Me.f_basicArrayListUtil.getImmutableInstance()
        End If
        Return CType(listCanBeNull, BasicArrayList)
        End Function
    End Class

End Namespace

