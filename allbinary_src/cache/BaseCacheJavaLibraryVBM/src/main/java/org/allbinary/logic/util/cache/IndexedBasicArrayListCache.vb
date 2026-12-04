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

    Public Class IndexedBasicArrayListCache
        Inherits BaseBasicArrayListCache
        Implements CacheInterface
        Public f_commonStrings As CommonStrings
        Public f_size As Integer
        Public f_index As Integer

        Private Sub jfields_IndexedBasicArrayListCache()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_size = 0
            Me.f_index = 0
        End Sub
    

        Public Shared Overloads Function createCache(ByVal size As Integer) As IndexedBasicArrayListCache
        Dim indexedBasicArrayListCache_ As IndexedBasicArrayListCache = New IndexedBasicArrayListCache()
        indexedBasicArrayListCache_.init(size)
        Return indexedBasicArrayListCache_
        End Function
    

        Public Sub New()
            Me.jfields_IndexedBasicArrayListCache()
        End Sub
    

        Public Overridable Overloads Sub init(ByVal size As Integer)
        If Me.f_size < size Then
            Me.f_list.ensureCapacity(size)
            If True Then
            Dim index As Integer = size - 1
            Do While index >= Me.f_size
                Me.addDefault()
            jcontinue1:
                index -= 1
            Loop
            End If
            jbreak1:
            Me.f_size = size
        End If
        End Sub
    

        Public Overridable Overloads Function getAt(ByVal index As Integer) As Object
        Return Me.f_list.f_objectArray(index)
        End Function
    

        Public Overridable Overloads Sub addDefault()
        End Sub
    

        Public Overridable Overloads Sub addObject(ByVal anyType As Object)
        Me.f_list.add(anyType)
        End Sub
    

        Public Overridable Overloads Sub add(ByVal cacheableInterface_ As CacheableInterface)
        Me.f_list.add(cacheableInterface_)
        End Sub
    

        Public Overridable Overloads Sub addArray(ByVal cacheableInterfaces As CacheableInterface())
        Throw JR.toThrow(New JException("No Imple"))
        End Sub
    

        Public Overridable Overloads Sub clear()
        Me.f_index = 0
        End Sub

        Private Sub jimpl_CacheInterface_add_1(ByVal jp0 As CacheableInterface) Implements CacheInterface.add
            Me.add(jp0)
        End Sub

        Private Sub jimpl_CacheInterface_addArray_2(ByVal jp0 As CacheableInterface()) Implements CacheInterface.addArray
            Me.addArray(jp0)
        End Sub

        Private Sub jimpl_CacheInterface_clear_3() Implements CacheInterface.clear
            Me.clear()
        End Sub
    End Class

End Namespace

