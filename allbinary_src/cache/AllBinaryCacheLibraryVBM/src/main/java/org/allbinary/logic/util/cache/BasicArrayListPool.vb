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

    Public Class BasicArrayListPool
        Inherits AbstractArrayListPool
    

        Public Sub New(ByVal cacheableInterfaceFactoryInterface_ As CacheableInterfaceFactoryInterface)
            MyBase.New(cacheableInterfaceFactoryInterface_)
        
        End Sub
    

        Public Overloads Overrides Sub clear()
        Me.f_buffers.clear()
        End Sub
    

        Public Overloads Overrides Function remove(ByVal key As Object) As CacheableInterface
        Dim size As Integer = Me.f_buffers.size()
        If size > 0 Then
            Return CType(Me.f_buffers.removeAt(size - 1), CacheableInterface)
        Else
            Return Me.f_cacheableInterfaceFactoryInterface.getInstance(key)
        End If
        End Function
    

        Public Overridable Overloads Sub addAll(ByVal usedList As BasicArrayList)
        If True Then
        Dim index As Integer = usedList.size()
        Do While (JR.preDec(index)) >= 0
            Dim anyType As CacheableInterface = CType(usedList.f_objectArray(index), CacheableInterface)
            Me.add(anyType)
        jcontinue1:
        Loop
        End If
        jbreak1:
        usedList.clear()
        End Sub
    

        Public Overridable Overloads Sub releaseUsedBackToPool(ByVal usedList As BasicArrayList)
        If True Then
        Dim index As Integer = usedList.size()
        Do While (JR.preDec(index)) >= 0
            Dim list As BasicArrayListCacheable = CType(usedList.f_objectArray(index), BasicArrayListCacheable)
            If list.size() = 0 Then
                usedList.removeAt(index)
                Me.add(list)
            End If
        jcontinue2:
        Loop
        End If
        jbreak2:
        End Sub
    End Class

End Namespace

