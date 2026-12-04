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

    Public Class ArtificialIntelligenceInterfaceFactoryInterfaceFactory
        Public f_list As BasicArrayList
        Public Shared f_SINGLETON As ArtificialIntelligenceInterfaceFactoryInterfaceFactory

        Shared Sub New()
            ArtificialIntelligenceInterfaceFactoryInterfaceFactory.f_SINGLETON = New ArtificialIntelligenceInterfaceFactoryInterfaceFactory()
        End Sub

        Public Sub New()
            Me.jfields_ArtificialIntelligenceInterfaceFactoryInterfaceFactory()
        End Sub

        Private Sub jfields_ArtificialIntelligenceInterfaceFactoryInterfaceFactory()
            Me.f_list = BasicArrayListUtil.getInstance().getImmutableInstance()
        End Sub
    

        Public Overridable Overloads Sub clear()
        Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As ArtificialIntelligenceInterfaceFactoryInterfaceFactory
        Return ArtificialIntelligenceInterfaceFactoryInterfaceFactory.f_SINGLETON
        End Function
    

        Public Overridable Overloads Function getInstanceFromCollection(ByVal hashtable_ As ABHashtable) As ArtificialIntelligenceInterfaceFactoryInterface
        Dim typeInteger As Object = CObj(hashtable_.[get](CObj(BasicAI.f_ID)))
        Dim type As Integer = JR.intValue(typeInteger)
        Dim artificialIntelligenceInterfaceFactoryInterface_ As ArtificialIntelligenceInterfaceFactoryInterface = CType(Me.f_list.f_objectArray(type - 1), ArtificialIntelligenceInterfaceFactoryInterface)
        Return artificialIntelligenceInterfaceFactoryInterface_
        End Function
    

        Public Overridable Overloads Sub add(ByVal artificialIntelligenceInterfaceFactoryInterface_ As ArtificialIntelligenceInterfaceFactoryInterface)
        Me.f_list.add(artificialIntelligenceInterfaceFactoryInterface_)
        End Sub
    End Class

End Namespace

