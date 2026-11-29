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

    Public Class TouchButtonFactory
        Public f_LIST_u4 As BasicArrayList
        Public f_list_u0 As BasicArrayList
        Public f_savedList As BasicArrayList
        Public f_saved As Boolean
        Public Shared f_SINGLETON As TouchButtonFactory

        Shared Sub New()
            TouchButtonFactory.f_SINGLETON = New TouchButtonFactory()
        End Sub

        Private Sub jfields_TouchButtonFactory()
            Me.f_LIST_u4 = BasicArrayListUtil.getInstance().getImmutableInstance()
            Me.f_list_u0 = Me.f_LIST_u4
            Me.f_savedList = Me.f_LIST_u4
            Me.f_saved = False
        End Sub
    

        Public Shared Overloads Function getInstance() As TouchButtonFactory
        Return TouchButtonFactory.f_SINGLETON
        End Function
    

        Public Sub New()
            Me.jfields_TouchButtonFactory()
        End Sub
    

        Public Overridable Overloads Sub defaultList()
        Me.f_list_u0 = Me.f_LIST_u4
        Me.toggle(False, Me.f_LIST_u4)
        End Sub
    

        Public Overridable Overloads Sub toggle(ByVal save As Boolean, ByVal list As BasicArrayList)
        If Not JR.same(list, BasicArrayListUtil.getInstance().getImmutableInstance()) Then
            Me.f_savedList = list
            If Not (Me.f_saved) Then
                Me.f_list_u0 = Me.f_savedList
            End If
        Else
            If save Then
                If Not (Me.f_saved) Then
                    Me.f_saved = True
                    Me.f_savedList = Me.f_list_u0
                    Me.f_list_u0 = Me.f_LIST_u4
                Else
                End If
            Else
                Me.f_list_u0 = Me.f_savedList
                Me.f_saved = False
            End If
        End If
        End Sub
    

        Public Overridable Overloads Sub setList(ByVal list As BasicArrayList)
        If list Is Nothing Then
            Throw JR.toThrow(New JException("Null List"))
        End If
        Me.f_list_u0 = list
        End Sub
    

        Public Overridable Overloads Function getList() As BasicArrayList
        Return Me.f_list_u0
        End Function
    End Class

End Namespace

