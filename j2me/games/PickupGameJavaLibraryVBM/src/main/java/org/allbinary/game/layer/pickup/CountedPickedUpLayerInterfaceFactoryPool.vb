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

    Public Class CountedPickedUpLayerInterfaceFactoryPool
        Public f_list As BasicArrayList
        Public Shared f_SINGLETON As CountedPickedUpLayerInterfaceFactoryPool

        Shared Sub New()
            CountedPickedUpLayerInterfaceFactoryPool.f_SINGLETON = New CountedPickedUpLayerInterfaceFactoryPool()
        End Sub
    

        Public Sub New()
        Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Overridable Overloads Function getList() As BasicArrayList
        Return Me.f_list
        End Function
    

        Public Shared Overloads Function getInstance() As CountedPickedUpLayerInterfaceFactoryPool
        Return CountedPickedUpLayerInterfaceFactoryPool.f_SINGLETON
        End Function
    

        Public Shared Overloads Sub init()
        CountedPickedUpLayerInterfaceFactoryPool.f_SINGLETON = New CountedPickedUpLayerInterfaceFactoryPool()
        End Sub
    End Class

End Namespace

