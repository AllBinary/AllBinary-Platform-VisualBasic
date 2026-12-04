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

    Public Class AbstractArrayListPool
        Implements PoolInterface
        Public f_commonStrings As CommonStrings
        Public f_buffers As BasicArrayList
        Public f_cacheableInterfaceFactoryInterface As CacheableInterfaceFactoryInterface

        Private Sub jfields_AbstractArrayListPool()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_buffers = New BasicArrayListD()
        End Sub
    

        Public Sub New(ByVal cacheableInterfaceFactoryInterface_ As CacheableInterfaceFactoryInterface)
            Me.jfields_AbstractArrayListPool()
        Me.f_cacheableInterfaceFactoryInterface = cacheableInterfaceFactoryInterface_
        End Sub
    

        Public Overridable Overloads Sub clear()
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Sub
    

        Public Overridable Overloads Function remove(ByVal key As Object) As CacheableInterface
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Function
    

        Public Overridable Overloads Sub add(ByVal cacheableInterface_ As CacheableInterface)
        Me.f_buffers.add(cacheableInterface_)
        End Sub
    

        Public Overridable Overloads Sub addArray(ByVal cacheableInterfaces As CacheableInterface())
        If True Then
        Dim index As Integer = 0
        Do While index < cacheableInterfaces.Length
            Me.f_buffers.add(cacheableInterfaces(index))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub

        Private Function jimpl_PoolInterface_remove_1(ByVal jp0 As Object) As CacheableInterface Implements PoolInterface.remove
            Return Me.remove(jp0)
        End Function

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

