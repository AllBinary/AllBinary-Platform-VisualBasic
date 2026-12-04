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

    Public Class MakeCountedPartsSingletonArrayFactory
        Public f_logUtil As LogUtil
        Public f_list As BasicArrayList
        Public Shared f_instance As MakeCountedPartsSingletonArrayFactory

        Shared Sub New()
            MakeCountedPartsSingletonArrayFactory.f_instance = New MakeCountedPartsSingletonArrayFactory()
        End Sub

        Public Sub New()
            Me.jfields_MakeCountedPartsSingletonArrayFactory()
        End Sub

        Private Sub jfields_MakeCountedPartsSingletonArrayFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_list = BasicArrayListUtil.getInstance().getImmutableInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As MakeCountedPartsSingletonArrayFactory
        Return MakeCountedPartsSingletonArrayFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getUpdated(ByVal partInterfaceArray As PartInterface()) As PartInterface()
        Me.f_list = New BasicArrayListD()
        If True Then
        Dim index As Integer = 0
        Do While index < partInterfaceArray.Length
            Me.f_list.add(partInterfaceArray(index))
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Dim countedBasicArrayList As BasicArrayList = CountedPickedUpLayerInterfaceFactoryPool.getInstance().getList()
        Dim layerInterfaceFactoryInterface_ As CountedPickedUpLayerInterfaceFactory = Nothing
        Dim size As Integer = countedBasicArrayList.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            layerInterfaceFactoryInterface_ = CType(countedBasicArrayList.f_objectArray(index), CountedPickedUpLayerInterfaceFactory)
            Me.f_list.add(New CountedLayerInterfaceFactoryPart(0, layerInterfaceFactoryInterface_))
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Total Parts: ")
        stringBuffer.appendint(Me.f_list.size())
        stringBuffer.append(" Counted: ")
        stringBuffer.appendint(countedBasicArrayList.size())
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, commonStrings_.f_GET_INSTANCE)
        Dim newPartInterfaceArray As PartInterface() = New PartInterface((Me.f_list.size()) - 1) {}
        Dim newSize As Integer = newPartInterfaceArray.Length
        If True Then
        Dim index As Integer = 0
        Do While index < newSize
            newPartInterfaceArray(index) = CType(Me.f_list.[get](index), PartInterface)
        jcontinue3:
            index += 1
        Loop
        End If
        jbreak3:
        Return newPartInterfaceArray
        End Function
    End Class

End Namespace

